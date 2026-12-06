// Deletes ALL invoices and subjects of a Fakturoid account (LIVE API; development accounts only).
//
// Usage:  dotnet run --project Altairis.Fakturoid.Client.Purge -- accountname clientid clientsecret
//
// Configuration (environment variable):
//   FAKTUROID_USER_AGENT  required; Fakturoid wants every request to name the calling application
//                         and a technical contact, e.g. "YourAppName (admin@contact.com)".
//
// The purge starts only after typing 'yes' at the prompt.

namespace Altairis.Fakturoid.Client.Purge {
    internal class Program {
        private static async Task Main(string[] args) {
            // Show banner
            Console.WriteLine("Fakturoid API v3 C#/.NET Client Purge Application");
            Console.WriteLine("https://github.com/graspea/invoicing-fakturoid-api");
            Console.WriteLine("Copyright (c) Michal A. Valášek - Altairis, 2013-2025; GRASPEA s.r.o. 2025-2026");
            Console.WriteLine();

            // Verify commandline arguments
            if (args.Length != 3) {
                Console.WriteLine("USAGE: fpurge accountname clientid clientsecret");
                return;
            }
            var accountName = args[0];
            var clientId = args[1];
            var clientSecret = args[2];

            // Create context
            var userAgent = Environment.GetEnvironmentVariable("FAKTUROID_USER_AGENT");
            if (string.IsNullOrWhiteSpace(userAgent)) {
                Console.WriteLine("Set environment variable FAKTUROID_USER_AGENT to \"YourAppName (contact@e-mail)\".");
                return;
            }
            var context = new FakturoidContext(new FakturoidContextOptions {
                AccountName = accountName,
                ClientId = clientId,
                ClientSecret = clientSecret,
                UserAgent = userAgent,
            });

            // Get account info
            var info = await context.GetAccountInfoAsync();
            Console.WriteLine("Company name:     {0}", info.Name);
            Console.WriteLine("Company reg. no.: {0}", info.RegistrationNo);
            Console.WriteLine("Account name:     {0}", info.Subdomain);
            Console.WriteLine();

            // Verify if user really wants to delete all
            var oldBg = Console.BackgroundColor;
            var oldFg = Console.ForegroundColor;
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.WriteLine("  This application will DELETE all subjects and invoices in this account!      ");
            Console.WriteLine("  It comes handy in development, but can be disastrous in production.          ");
            Console.WriteLine("-------------------------------------------------------------------------------");
            Console.BackgroundColor = oldBg;
            Console.ForegroundColor = oldFg;

            Console.WriteLine();
            Console.WriteLine("Type 'yes' (without quotes) and press ENTER if you want to do that.");
            var r = Console.ReadLine();
            if (r != "yes") {
                Console.WriteLine("Cancelled.");
                return;
            }
            Console.WriteLine();

            // Delete all invoices
            Console.Write("Getting list of invoices...");
            var invoices = await context.Invoices.SelectAsync();
            Console.WriteLine($"OK, {invoices.Count()} items");

            Console.WriteLine("Deleting invoices:");
            foreach (var invoice in invoices) {
                Console.Write($"  #{invoice.Id}: ({invoice.Number}) {invoice.ClientName}...");
                await context.Invoices.DeleteAsync(invoice.Id);
                Console.WriteLine("OK");
            }

            // Delete all subjects
            Console.Write("Getting list of subjects...");
            var subjects = await context.Subjects.SelectAsync();
            Console.WriteLine($"OK, {subjects.Count()} items");

            Console.WriteLine("Deleting subjects:");
            foreach (var subject in subjects) {
                Console.Write($"  #{subject.Id}: {subject.Name}...");
                await context.Subjects.DeleteAsync(subject.Id);
                Console.WriteLine("OK");
            }

            // Okay
            Console.WriteLine("Program execution terminated successfully.");
        }
    }
}
