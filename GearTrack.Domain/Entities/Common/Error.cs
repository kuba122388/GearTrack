using System;
using System.Collections.Generic;
using System.Linq;

namespace GearTrack.Domain.Entities.Common
{
    public class Error
    {
        // 1. Unikalny kod błędu (np. "AUTH_INVALID_CREDENTIALS") - bardzo przydatne dla Frontendu
        public string Code { get; private set; }

        // 2. Kolekcja wiadomości
        public string[] Messages { get; private set; }

        // 3. Stack trace jako bezpieczny string (tylko do debugowania)
        public string? StackTrace { get; private set; }

        // Helper dla GraphQL, aby łatwo dobrać się do głównej treści błędu
        public string Message => Messages.Length > 0 ? Messages[0] : "Wystąpił nieoczekiwany błąd.";

        // ==========================================
        // KONSTRUKTORY
        // ==========================================

        private Error()
        {
            Code = "GENERAL_ERROR";
            Messages = [];
        }

        // Podstawowy konstruktor: Kod + Wiadomość
        public Error(string code, string message)
        {
            Code = code;
            Messages = string.IsNullOrWhiteSpace(message) ? [] : [message];
        }

        // Dla wielu wiadomości (np. błędy walidacji)
        public Error(string code, IEnumerable<string> messages)
        {
            Code = code;
            Messages = messages?.Where(m => !string.IsNullOrWhiteSpace(m)).ToArray() ?? [];
        }

        // Specjalny statyczny kreator: Zamiana Exception na bezpieczny Error
        // Używamy tego w warstwie Application/Infrastructure
        public static Error FromException(Exception ex, string? customCode = null)
        {
            return new Error
            {
                Code = customCode ?? ex.GetType().Name.ToUpper().Replace("EXCEPTION", ""),
                Messages = [ex.Message],
                StackTrace = ex.StackTrace // Przechowujemy tylko tekst, nie cały obiekt!
            };
        }
    }
}