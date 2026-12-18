using Lab2.Interfaces;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Задание 1. Простые интерфейсы ===");
var p = new Point(1, 2);
p.Move(3, -1);
Console.WriteLine($"Точка после Move(3, -1): ({p.X}, {p.Y})");
var drawables = new List<IDrawable> { new Circle(2), new Rectangle(3, 4) };
Canvas.DrawAll(drawables);

Console.WriteLine("\n=== Задание 2. Наследование интерфейсов ===");
ShapeInfo.PrintShapeInfo(new Circle(2));
ShapeInfo.PrintShapeInfo(new Rectangle(3, 4));
var cube = new Cube(3);
ShapeInfo.PrintShapeInfo(cube);
Console.WriteLine($"Объём куба: {cube.GetVolume():F2}");

Console.WriteLine("\n=== Задание 3. Разделение интерфейсов (ISP) ===");
var badPrinter = new BadPrinter();
badPrinter.Print("Отчёт");
try { badPrinter.Scan(); }
catch (NotSupportedException ex) { Console.WriteLine($"Нарушение ISP: {ex.Message}"); }
new Printer().Print("Отчёт");
Console.WriteLine(new Scanner().Scan());
var mfu = new MultifunctionDevice();
mfu.Print("Договор");
Console.WriteLine(mfu.Scan());
mfu.SendFax("+7-495-000-00-00", "Договор");

Console.WriteLine("\n=== Задание 4. Интерфейсы и зависимости ===");
Payments.ProcessPayment(new CreditCard("4276 **** **** 1234"), 1500m);
Payments.ProcessPayment(new Cash(), 250m);
Worker.DoWork(new ConsoleLogger());
var file = Path.Combine(Path.GetTempPath(), "lab2.log");
Worker.DoWork(new FileLogger(file));
Console.WriteLine($"Лог записан в файл: {file}");
