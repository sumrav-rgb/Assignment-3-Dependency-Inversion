using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Assignment 3 - Refactoring and Removing Dependencies
// In this assignment I am removing hard dependencies from the original code
// and applying the Dependency Inversion Principle (the 'D' in SOLID).
// My approach: extract interfaces, inject dependencies through the constructor,
// and keep the Composition Root (Main) as the only place that knows about concrete classes.

namespace Assignment3
{
    // WHAT I ADDED: These three interfaces did not exist in the original code at all.
    // I created them to act as abstractions between OrderService and the concrete classes.
    // Before, OrderService was directly tied to EmailService, InventoryService, and PaymentService.
    // Now it only knows about these interfaces, which breaks the hard dependency.

    public interface IEmailService
    {
        void SendConfirmationEmail(string customerEmail);
    }

    public interface IInventoryService
    {
        void UpdateInventory(string product, int quantity);
    }

    public interface IPaymentService
    {
        void ChargeCustomer(string customerName, decimal amount);
    }


    // WHAT CHANGED: In the original code these three classes existed but did NOT implement any interface.
    // For example the original was:
    //
    //      public class EmailService { ... }
    //      public class InventoryService { ... }
    //      public class PaymentService { ... }
    //
    // I added ": IEmailService", ": IInventoryService", and ": IPaymentService" to each class.
    // The method bodies inside are completely untouched — I only changed the class declarations.

    public class EmailService : IEmailService
    {
        public void SendConfirmationEmail(string customerEmail)
        {
            Console.WriteLine($"Email sent to {customerEmail}");
        }
    }

    public class InventoryService : IInventoryService
    {
        public void UpdateInventory(string product, int quantity)
        {
            Console.WriteLine($"Inventory updated for {product}, quantity reduced by {quantity}");
        }
    }

    public class PaymentService : IPaymentService
    {
        public void ChargeCustomer(string customerName, decimal amount)
        {
            Console.WriteLine($"Charged {customerName} amount: {amount}");
        }
    }


    public class OrderService
    {
        // WHAT CHANGED: In the original code the fields were concrete types:
        //
        //      private EmailService _emailService;
        //      private InventoryService _inventoryService;
        //      private PaymentService _paymentService;
        //
        // I changed them to interface types so OrderService depends on
        // abstractions instead of concrete implementations.
        // I also added "readonly" since these should never be reassigned after construction.
        private readonly IEmailService _emailService;
        private readonly IInventoryService _inventoryService;
        private readonly IPaymentService _paymentService;

        // WHAT CHANGED: This is the biggest change in the assignment.
        // The original constructor looked like this:
        //
        //      public OrderService()
        //      {
        //          _emailService = new EmailService();
        //          _inventoryService = new InventoryService();
        //          _paymentService = new PaymentService();
        //      }
        //
        // The problem with the original: OrderService was creating its own dependencies
        // using "new" inside the constructor. This hard-codes the concrete classes
        // directly into OrderService, making it impossible to swap implementations
        // or write unit tests without changing this class.
        //
        // My fix: I removed the "new" calls entirely and replaced the no-argument
        // constructor with a constructor that receives the dependencies from outside.
        // This is called Constructor Injection — the caller decides what gets passed in,
        // not the class itself.
        public OrderService(IEmailService emailService,
                            IInventoryService inventoryService,
                            IPaymentService paymentService)
        {
            _emailService = emailService;
            _inventoryService = inventoryService;
            _paymentService = paymentService;
        }

        // WHAT CHANGED: Nothing. ProcessOrder is identical to the original.
        // This proves that removing the dependency did not break any functionality.
        public void ProcessOrder(string customerName, string customerEmail, string product, int quantity, decimal price)
        {
            _paymentService.ChargeCustomer(customerName, price * quantity);
            _inventoryService.UpdateInventory(product, quantity);
            _emailService.SendConfirmationEmail(customerEmail);

            Console.WriteLine("Order processed successfully.");
        }
    }


    public class Program
    {
        public static void Main(string[] args)
        {
            // WHAT CHANGED: The original Main() looked like this:
            //
            //      OrderService orderService = new OrderService();
            //      orderService.ProcessOrder("Alan", "alan@macewan.ca", "Laptop", 1, 999.99m);
            //
            // The original only had one line to create OrderService because the constructor
            // was building everything internally with "new". That was the problem.
            //
            // My fix: I moved all the "new" calls here into Main() instead.
            // This is called the Composition Root — the one place in the program
            // where concrete classes are created and wired together.
            // I create each service as its interface type, then inject them into OrderService.

            // Creating concrete implementations and storing as interface types
            IEmailService emailService = new EmailService();
            IInventoryService inventoryService = new InventoryService();
            IPaymentService paymentService = new PaymentService();

            // Injecting the dependencies through the constructor
            OrderService orderService = new OrderService(emailService, inventoryService, paymentService);

            // This line is exactly the same as the original — the output is unchanged
            orderService.ProcessOrder("Alan", "alan@macewan.ca", "Laptop", 1, 999.99m);
        }
    }
}