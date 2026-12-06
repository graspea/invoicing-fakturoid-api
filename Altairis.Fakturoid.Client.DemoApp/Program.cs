// Demo application for the Fakturoid API v3 client. It talks to the LIVE API of the given account.
//
// Usage:  dotnet run --project Altairis.Fakturoid.Client.DemoApp -- accountname clientid clientsecret
//
// Configuration (environment variable):
//   FAKTUROID_USER_AGENT  required; Fakturoid wants every request to name the calling application
//                         and a technical contact, e.g. "YourAppName (admin@contact.com)".

using Altairis.Fakturoid.Client.Models;

namespace Altairis.Fakturoid.Client.DemoApp {
    internal class Program {
        private static FakturoidContext context = null!;

        private static async Task Main(string[] args) {
            Console.WriteLine("Fakturoid API v3 C#/.NET Client Demo Application");
            Console.WriteLine("https://github.com/graspea/invoicing-fakturoid-api");
            Console.WriteLine("Copyright (c) Michal A. Valášek - Altairis, 2013-2025; GRASPEA s.r.o. 2025-2026");
            Console.WriteLine();

            // Verify commandline arguments
            if (args.Length != 3) {
                Console.WriteLine("USAGE: fdemo accountname clientid clientsecret");
                return;
            }
            var accountName = args[0];
            var clientId = args[1];
            var clientSecret = args[2];
            var userAgent = Environment.GetEnvironmentVariable("FAKTUROID_USER_AGENT");
            if (string.IsNullOrWhiteSpace(userAgent)) {
                Console.WriteLine("Set environment variable FAKTUROID_USER_AGENT to \"YourAppName (contact@e-mail)\".");
                return;
            }

            // Create context
            context = new FakturoidContext(new FakturoidContextOptions {
                AccountName = accountName,
                ClientId = clientId,
                ClientSecret = clientSecret,
                UserAgent = userAgent,
            });

            // Do some magic
            await ShowAccountInfo();
            await ShowSubjects();
            await SearchSubjects("Company");
            await ShowTodos();
            await ShowEvents();
            await ShowInvoices();

            // Wait for ENTER
            Console.WriteLine("Press ENTER to continue...");
            Console.ReadLine();
        }

        private static async Task ShowInvoices() {
            Console.Write("Creating new subject...");
            var subject = new FakturoidSubject {
                Name = "ACME, s. r. o.",
                Street = "Testovací 123",
                City = "Praha",
                Zip = "11000",
                Country = "CZ",
                RegistrationNo = "12345678",
                VatNo = "CZ12345678",
                Email = "acmecorp@mailinator.com"
            };
            var subjectId = await context.Subjects.CreateAsync(subject);
            Console.WriteLine($"OK, ID={subjectId}");

            Console.Write("Creating new invoice...");
            var newInvoice = new FakturoidInvoice {
                SubjectId = subjectId, 
                ClientStreet = "Jiná ulice 123",
                Lines = new List<FakturoidLine>(),
            };
            newInvoice.Lines.Add(new FakturoidLine { Name = "Položka 1", Quantity = 1, UnitName = "ks", UnitPrice = 100, VatRate = 21 });
            newInvoice.Lines.Add(new FakturoidLine { Name = "Položka 2", Quantity = 3, UnitName = "hod.", UnitPrice = 1234, VatRate = 21 });
            var newInvoiceId = await context.Invoices.CreateAsync(newInvoice);
            Console.WriteLine($"OK, ID={newInvoiceId}");

            Console.Write("Reading back invoice information...");
            newInvoice = await context.Invoices.SelectSingleAsync(newInvoiceId);
            Console.WriteLine("OK");

            Console.Write("Deleting invoice...");
            await context.Invoices.DeleteAsync(newInvoiceId);
            Console.WriteLine("OK");

            Console.Write("Deleting subject...");
            await context.Subjects.DeleteAsync(subjectId);
            Console.WriteLine("OK");
        }

        private static async Task ShowSubjects() {
            Console.Write("Creating new subject...");
            var subject = new FakturoidSubject {
                Name = "Example, s. r. o.",
                Street = "Testovací 1",
                City = "Praha",
                Zip = "11000",
                Country = "CZ",
                RegistrationNo = "87654321",
                VatNo = "CZ87654321",
            };
            var newId = await context.Subjects.CreateAsync(subject);
            Console.WriteLine("OK, ID={0}", newId);

            Console.Write("Getting information about newly created subject...");
            subject = await context.Subjects.SelectSingleAsync(newId);
            Console.WriteLine("OK, listing properties:");
            subject.DumpProperties(Console.Out, "\t");

            Console.Write("Updating subject...");
            var rng = new Random();
            subject.CustomId = rng.Next(rng.Next()).ToString();
            subject = await context.Subjects.UpdateAsync(subject);
            Console.WriteLine("OK, listing properties:");
            subject.DumpProperties(Console.Out, "\t");

            try {
                Console.Write("Causing intentional error...");
                await context.Subjects.CreateAsync(subject);
                Console.WriteLine("OK (that's unexpected!)");
            } catch (FakturoidException fex) {
                Console.WriteLine("Failed! (that's expected)");
                Console.WriteLine(fex.Message);
                foreach (var item in fex.Errors) {
                    Console.WriteLine($"\tProperty '{item.Key}': {item.Value}");
                }
            }

            Console.Write("Deleting newly created subject...");
            await context.Subjects.DeleteAsync(newId);
            Console.WriteLine("OK");

            Console.WriteLine();
        }

        private static async Task SearchSubjects(string searchTerm) {
            Console.Write($"Searching Subjects. Term: {searchTerm}...");
            var subjects = await context.Subjects.SearchAsync(searchTerm);
            Console.WriteLine("OK");
            foreach (var subject in subjects) {
                Console.WriteLine($"Name: {subject.Name}, RegNo: {subject.RegistrationNo}");
            }
            Console.WriteLine();
        }

        private static async Task ShowTodos() {
            Console.Write("Getting all todos...");
            var items = await context.Todos.SelectAsync();
            Console.WriteLine("OK");

            foreach (var item in items) {
                Console.WriteLine($"{item.CreatedAt}: ({item.Name}) {item.Text} {(item.CompletedAt.HasValue ? "(completed)" : "(not completed)")}");
            }
            Console.WriteLine();
        }

        private static async Task ShowEvents() {
            Console.Write("Getting all events in last 24 hours...");
            var items = await context.Events.SelectAsync(DateTime.Now.AddDays(-1));
            Console.WriteLine("OK");

            foreach (var item in items) {
                Console.WriteLine($"{item.CreatedAt}: ({item.Name}) {item.Text}");
            }
            Console.WriteLine();
        }

        private static async Task ShowAccountInfo() {
            Console.Write("Getting account information...");
            var ai = await context.GetAccountInfoAsync();
            Console.WriteLine("OK");
            ai.DumpProperties(Console.Out, "\t");

            Console.Write("Getting bank accounts...");
            var ba = (await context.BankAccounts.SelectAsync()).ToArray();
            Console.WriteLine("OK, {0} found", ba.Length);
            for (var i = 0; i < ba.Length; i++) {
                Console.WriteLine("Item #{0}:", i);
                ba[i].DumpProperties(Console.Out, "\t");
            }

            Console.Write("Getting number formats...");
            var nf = (await context.NumberFormats.SelectAsync()).ToArray();
            Console.WriteLine("OK, {0} found", nf.Length);
            for (var i = 0; i < nf.Length; i++) {
                Console.WriteLine("Item #{0}:", i);
                nf[i].DumpProperties(Console.Out, "\t");
            }

            Console.WriteLine();
        }

    }
}
