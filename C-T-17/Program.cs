using C_T_17;

// //1
// Circle circle1 = new(10.5);
// Console.WriteLine(circle1.GetArea());
// Console.WriteLine(circle1.GetPerimeter());
// circle1.SetRadius(5);
// circle1.SetColor("blue");
// circle1.SetFilled(false);
// Console.WriteLine(circle1.GetArea());
// Console.WriteLine(circle1.GetPerimeter());
// Console.WriteLine(circle1.ToString());

// Console.WriteLine();

// Restangle rectangle1 = new(8.5, 4);
// Console.WriteLine(rectangle1.GetArea());
// Console.WriteLine(rectangle1.GetPerimeter());
// rectangle1.SetLength(9.9);
// rectangle1.SetWidth(7.9);
// Console.WriteLine(rectangle1.GetArea());
// Console.WriteLine(rectangle1.GetPerimeter());
// Console.WriteLine(rectangle1.ToString());

// Console.WriteLine();

// Square square1 = new(11);
// Console.WriteLine(square1.GetArea());
// Console.WriteLine(square1.GetPerimeter());
// square1.SetLength(13);
// square1.SetWidth(15);
// Console.WriteLine(square1.GetLength());
// Console.WriteLine(square1.GetWidth());


//2
ResizableCircle resizecircle1 = new ResizableCircle(10);

Console.WriteLine(resizecircle1);

resizecircle1.Resize(100);

Console.WriteLine("After resize:");
Console.WriteLine(resizecircle1);