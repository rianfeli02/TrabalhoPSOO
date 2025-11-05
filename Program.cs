using System;

namespace NotificationSystem
{
    // --- Estratégia (Interface) ---
    public interface INotificationStrategy
    {
        void Send(string message);
    }

    // --- Estratégias Concretas ---
    public class EmailNotification : INotificationStrategy
    {
        public void Send(string message)
        {
            Console.WriteLine($"📧 Enviando e-mail: {message}");
        }
    }

    public class SmsNotification : INotificationStrategy
    {
        public void Send(string message)
        {
            Console.WriteLine($"📱 Enviando SMS: {message}");
        }
    }

    public class PushNotification : INotificationStrategy
    {
        public void Send(string message)
        {
            Console.WriteLine($"🔔 Enviando notificação push: {message}");
        }
    }

    // --- Contexto ---
    public class Notifier
    {
        private INotificationStrategy _strategy;

        public void SetStrategy(INotificationStrategy strategy)
        {
            _strategy = strategy;
        }

        public void Notify(string message)
        {
            if (_strategy == null)
            {
                Console.WriteLine("⚠ Nenhuma estratégia de notificação definida!");
                return;
            }

            _strategy.Send(message);
        }
    }

    // --- Programa Principal ---
    class Program
    {
        static void Main(string[] args)
        {
            Notifier notifier = new Notifier();

            // Escolhendo tipo de notificação dinamicamente
            Console.WriteLine("Escolha o tipo de notificação:");
            Console.WriteLine("1 - Email");
            Console.WriteLine("2 - SMS");
            Console.WriteLine("3 - Push");
            Console.Write("Opção: ");
            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    notifier.SetStrategy(new EmailNotification());
                    break;
                case "2":
                    notifier.SetStrategy(new SmsNotification());
                    break;
                case "3":
                    notifier.SetStrategy(new PushNotification());
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    return;
            }

            Console.Write("\nDigite a mensagem para enviar: ");
            string message = Console.ReadLine();

            Console.WriteLine();
            notifier.Notify(message);

            Console.WriteLine("\n✅ Notificação enviada com sucesso!");
        }
    }
}
