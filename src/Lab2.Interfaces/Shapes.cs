namespace Lab2.Interfaces;

// ---------- Задание 1 ----------

/// <summary>Объект, который можно переместить.</summary>
public interface IMovable
{
    void Move(int x, int y);
}

/// <summary>Объект, который можно нарисовать.</summary>
public interface IDrawable
{
    void Draw();
}

public class Point : IMovable
{
    public Point(int x, int y) { X = x; Y = y; }
    public int X { get; private set; }
    public int Y { get; private set; }

    /// <summary>Сдвиг точки на (x, y).</summary>
    public void Move(int x, int y)
    {
        X += x;
        Y += y;
    }
}

/// <summary>Рисует любые объекты через общий интерфейс (полиморфизм).</summary>
public static class Canvas
{
    public static void DrawAll(List<IDrawable> items)
    {
        foreach (var item in items)
            item.Draw();
    }
}

// ---------- Задание 2 ----------

/// <summary>Плоская фигура.</summary>
public interface IShape
{
    double GetArea();
    double GetPerimeter();
}

/// <summary>Объёмная фигура наследует IShape и добавляет объём.</summary>
public interface I3DShape : IShape
{
    double GetVolume();
}

public class Circle : IShape, IDrawable
{
    public Circle(double radius) => Radius = radius;
    public double Radius { get; }
    public double GetArea() => Math.PI * Radius * Radius;
    public double GetPerimeter() => 2 * Math.PI * Radius;
    public void Draw() => Console.WriteLine($"Рисую круг радиусом {Radius}");
}

public class Rectangle : IShape, IDrawable
{
    public Rectangle(double width, double height) { Width = width; Height = height; }
    public double Width { get; }
    public double Height { get; }
    public double GetArea() => Width * Height;
    public double GetPerimeter() => 2 * (Width + Height);
    public void Draw() => Console.WriteLine($"Рисую прямоугольник {Width}x{Height}");
}

public class Cube : I3DShape
{
    public Cube(double side) => Side = side;
    public double Side { get; }
    /// <summary>Площадь полной поверхности.</summary>
    public double GetArea() => 6 * Side * Side;
    /// <summary>Сумма длин всех 12 рёбер.</summary>
    public double GetPerimeter() => 12 * Side;
    public double GetVolume() => Side * Side * Side;
}

public static class ShapeInfo
{
    public static void PrintShapeInfo(IShape shape) =>
        Console.WriteLine($"{shape.GetType().Name}: площадь = {shape.GetArea():F2}, периметр = {shape.GetPerimeter():F2}");
}
