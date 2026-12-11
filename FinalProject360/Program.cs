using FinalProject360.Behavioral;
using FinalProject360.Behavioral.Concrete_Strategies;
using FinalProject360.Behavioral.Context;
using FinalProject360.Creational;
using FinalProject360.Creational.Creator;
using FinalProject360.Structural;
using FinalProject360.Structural.Adaptee;
using FinalProject360.Structural.Adapter;
using FinalProject360.Structural.Target_Interface;

Console.WriteLine("=== 1. CREATIONAL: FACTORY METHOD ===");
NotificationCreator emailCreator = new EmailNotificationCreator();
emailCreator.Notify("Order #1042 confirmed");

NotificationCreator smsCreator = new SmsNotificationCreator();
smsCreator.Notify("Login code: 739104.");

Console.WriteLine("\n=== 2. STRUCTURAL: ADAPTER ===");
LegacyPaymentProcessor legacyGateway = new();
IPaymentProcessor paymentProcessor = new PaymentProcessorAdapter(legacyGateway);
paymentProcessor.Pay(49.99m);
paymentProcessor.Pay(125.00m);

Console.WriteLine("\n=== 3. BEHAVIORAL: STRATEGY ===");
decimal weightKg = 3.0m;
decimal subtotal = 80.00m;

ShippingCalculator calculator = new ShippingCalculator(new StandardShippingStrategy());
Console.WriteLine($"[Strategy - Standard] ${calculator.GetShippingTotal(weightKg, subtotal):F2}");

calculator.SetStrategy(new ExpressShippingStrategy());
Console.WriteLine($"[Strategy - Express] ${calculator.GetShippingTotal(weightKg, subtotal):F2}");

calculator.SetStrategy(new PickupShippingStrategy());
Console.WriteLine($"[Strategy - Pickup] ${calculator.GetShippingTotal(weightKg, subtotal):F2}");
