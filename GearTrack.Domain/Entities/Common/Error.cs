using System;
using System.Collections.Generic;
using System.Linq;

namespace GearTrack.Domain.Entities.Common
{
    public class Error
    {
        // 1. Kolekcja wszystkich wiadomości o błędach
        public string[] Messages { get; private set; }

        // 2. Główny wyjątek (opcjonalny)
        public Exception? Exception { get; private set; }

        // 3. Zwraca pierwszą wiadomość z tablicy lub pusty string, jeśli brak błędów.
        // Alternatywnie możesz tu użyć: string.Join("; ", Messages) aby złączyć wszystkie.
        public string Message => Messages.Length > 0 ? Messages[0] : string.Empty;

        // ==========================================
        // KONSTRUKTORY
        // ==========================================

        // Konstruktor bezparametrowy (prywatny) - przydatny dla np. Entity Framework lub deserializacji JSON
        private Error()
        {
            Messages = [];
        }

        // 1. Konstruktor dla pojedynczej wiadomości
        public Error(string message)
        {
            Messages = string.IsNullOrWhiteSpace(message)
                ? []
                : [message];
        }

        // 2. Konstruktor dla wielu wiadomości (dzięki 'params' można podawać je po przecinku)
        public Error(params string[] messages)
        {
            // Filtrujemy nulle i puste stringi na wypadek brudnych danych wejściowych
            Messages = messages?.Where(m => !string.IsNullOrWhiteSpace(m)).ToArray()
                       ?? [];
        }

        // 3. Konstruktor dla listy/kolekcji wiadomości (np. z FluentValidation)
        public Error(IEnumerable<string> messages)
        {
            Messages = messages?.Where(m => !string.IsNullOrWhiteSpace(m)).ToArray()
                       ?? [];
        }

        // 4. Konstruktor na podstawie samego wyjątku
        public Error(Exception exception)
        {
            Exception = exception;
            Messages = [exception.Message];
        }

        // 5. Konstruktor przyjmujący własną wiadomość ORAZ wyjątek
        public Error(string message, Exception exception)
        {
            Exception = exception;
            Messages = [message];
        }
    }
}