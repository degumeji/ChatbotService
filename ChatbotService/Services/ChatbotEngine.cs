﻿using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using ChatbotService.Models;

namespace ChatbotService.Services
{
    public class ChatbotEngine
    {
        private readonly ConcurrentDictionary<string, UserContext> _sessions = new();
        private readonly IExternalApiService _apiService;

        public ChatbotEngine(IExternalApiService apiService) => _apiService = apiService;

        public async Task<string> ProcessMessage(string? conversationId, string input)
        {
            string text = input.Trim();
            string lowerText = text.ToLower();

            if (string.IsNullOrEmpty(conversationId)) return "ID de conversación no válido.";

            // Comando: Cancelar
            if (lowerText == "cancelar")
            {
                _sessions.TryRemove(conversationId, out _);
                return "Flujo cancelado correctamente. ¿En qué más puedo ayudarte?";
            }

            // Comando: Consultar Ticket
            var match = Regex.Match(lowerText, @"tck-\d+");
            if (match.Success)
            {
                try
                {
                    return await _apiService.GetTicketStatus(match.Value.ToUpper());
                }
                catch (Exception)
                {
                    return "Hubo un problema al consultar el estado de tu ticket. Por favor, intenta más tarde.";
                }
            }

            var context = _sessions.GetOrAdd(conversationId, new UserContext { ConversationId = conversationId });

            return context.CurrentStep switch
            {
                ConversationStep.None => HandleInitialStep(context, lowerText),
                ConversationStep.AwaitingName => HandleNameStep(context, text),
                ConversationStep.AwaitingEmail => HandleEmailStep(context, lowerText),
                ConversationStep.AwaitingDescription => HandleDescriptionStep(context, text),
                ConversationStep.AwaitingConfirmation => await HandleConfirmationStep(context, lowerText),
                _ => "Error en el flujo."
            };
        }

        private string HandleInitialStep(UserContext ctx, string input)
        {
            if (input.Contains("crear un ticket"))
            {
                ctx.CurrentStep = ConversationStep.AwaitingName;
                return "Iniciando reporte. ¿Cuál es tu nombre completo?";
            }
            return "Hola, soy tu asistente de soporte. Puedes decir 'Quiero crear un ticket' o consultar un estado (ej: ver estado del ticket TCK-123).";
        }

        private string HandleNameStep(UserContext ctx, string input)
        {
            ctx.DraftTicket.Name = input;
            ctx.CurrentStep = ConversationStep.AwaitingEmail;
            return $"Gracias {input}. Ahora, ingresa tu correo electrónico:";
        }

        private string HandleEmailStep(UserContext ctx, string input)
        {
            if (!Regex.IsMatch(input, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return "Formato de email inválido. Inténtalo de nuevo:";
            }
            ctx.DraftTicket.Email = input;
            ctx.CurrentStep = ConversationStep.AwaitingDescription;
            return "Describe brevemente tu problema:";
        }

        private string HandleDescriptionStep(UserContext ctx, string input)
        {
            ctx.DraftTicket.Description = input;
            ctx.CurrentStep = ConversationStep.AwaitingConfirmation;
            return $"Resumen del Ticket:\n- Nombre: {ctx.DraftTicket.Name}\n- Email: {ctx.DraftTicket.Email}\n- Problema: {ctx.DraftTicket.Description}\n\n¿Confirmas la creación? (Sí/No)";
        }

        private async Task<string> HandleConfirmationStep(UserContext ctx, string input)
        {
            if (input == "si" || input == "sí" || input == "confirmar")
            {
                try
                {
                    var id = await _apiService.CreateTicket(ctx.DraftTicket);
                    _sessions.TryRemove(ctx.ConversationId!, out _);
                    return $"Ticket generado con éxito. ID: {id}";
                }
                catch (Exception)
                {
                    return "Hubo un problema al conectar con el sistema de tickets. Por favor, intenta de nuevo más tarde.";
                }
            }
            return "Operación pendiente. Confirma con 'Sí' o escribe 'cancelar'.";
        }
    }
}