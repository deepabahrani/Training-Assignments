namespace ATMMachine
{
    // 1. Delegate: Defines the method signature for notifications
    delegate void Notify(string message);

    class ATM
    {
        // Account balance
        public double balance = 10000;

        // 2. Event: Announces that a withdrawal has happened
        public event Notify WithdrawalCompleted;

        public void Withdraw(double amount)
        {
            string message;

            // Check whether balance is sufficient
            if (amount > 0 && amount <= balance)
            {
                balance = balance - amount;

                message = "Withdrawal Successful! Amount: Rs." + amount;
                Console.WriteLine(message);
            }
            else
            {
                message = "Withdrawal Failed! Insufficient balance or invalid amount.";
                Console.WriteLine(message);
            }

            // 3. Raise the event
            // Notify all subscribed methods
            if (WithdrawalCompleted != null)
            {
                WithdrawalCompleted(message);
            }
        }
    }

    class Program
    {
        // SMS notification method
        static void SendSMS(string message)
        {
            Console.WriteLine("SMS: " + message);
        }

        // WhatsApp notification method
        static void SendWhatsApp(string message)
        {
            Console.WriteLine("WhatsApp: " + message);
        }

        static void Main(string[] args)
        {
            ATM atm = new ATM();

            Console.WriteLine("Welcome to ATM Machine");

            // Ask for withdrawal amount
            Console.Write("Enter withdrawal amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            // Ask for SMS subscription
            Console.Write("Subscribe for SMS? (yes/no): ");
            string sms = Console.ReadLine().ToLower();

            // Ask for WhatsApp subscription
            Console.Write("Subscribe for WhatsApp? (yes/no): ");
            string whatsapp = Console.ReadLine().ToLower();

            // 4. Subscribe methods to the event
            if (sms == "yes")
            {
                atm.WithdrawalCompleted += SendSMS;
            }

            if (whatsapp == "yes")
            {
                atm.WithdrawalCompleted += SendWhatsApp;
            }

            // Perform withdrawal
            atm.Withdraw(amount);

            // If nobody subscribed, only console output is displayed
            if (sms != "yes" && whatsapp != "yes")
            {
                Console.WriteLine("No notification subscription found.");
            }

            Console.WriteLine("Remaining Balance: Rs." + atm.balance);
        }
    }
}
