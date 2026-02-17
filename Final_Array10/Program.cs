using System; // ใช้สำหรับ Console (รับค่า/แสดงผล)


// ==============================
// Class Product = แบบฟอร์มสินค้า 1 ชิ้น
// ==============================
class Product
{
    // ------------------------------
    // 1) Private Fields (ข้อมูลข้างใน)
    // ------------------------------
    private int _productId;      // เก็บรหัสสินค้า
    private string _modelName;  // เก็บชื่อรุ่นสินค้า
    private double _price;      // เก็บราคาสินค้า

    // ------------------------------
    // 2) Properties (Encapsulation)
    // ใช้ Get/Set เพื่อเข้าถึงข้อมูล Private
    // ------------------------------

    public int ProductId
    {
        get { return _productId; }     // อ่านค่า
        set { _productId = value; }    // กำหนดค่า
    }

    public string ModelName
    {
        get { return _modelName; }
        set { _modelName = value; }
    }

    public double Price
    {
        get { return _price; }
        set { _price = value; }
    }

    // ------------------------------
    // 3) Constructor (สร้างสินค้าใหม่)
    // เรียกใช้ตอน new Product(...)
    // ------------------------------
    public Product(int id, string model, double price)
    {
        _productId = id;       // รับค่า id มาเก็บ
        _modelName = model;    // รับค่า model มาเก็บ
        _price = price;        // รับค่า price มาเก็บ
    }

    // ------------------------------
    // 4) Method แสดงข้อมูลสินค้า
    // ------------------------------
    public void DisplayInfo()
    {
        Console.WriteLine(
            "ID: " + _productId +
            " | Model: " + _modelName +
            " | Price: " + _price.ToString("0.00")
        );
    }
}


// ==============================
// Program หลัก
// ==============================
class Program
{
    static void Main(string[] args)
    {
        // ------------------------------
        // 1) สร้าง Array เก็บสินค้า 3 รายการ
        // ------------------------------
        Product[] products = new Product[3];

        Console.WriteLine("=== รับข้อมูลสินค้า 3 รายการ ===\n");

        // ------------------------------
        // 2) Loop รับข้อมูลสินค้า 3 รอบ
        // ------------------------------
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("กรอกข้อมูลสินค้าชิ้นที่ " + (i + 1));

            // รับรหัสสินค้า
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            // รับชื่อรุ่นสินค้า
            Console.Write("Enter Model Name: ");
            string model = Console.ReadLine();

            // รับราคาสินค้า
            Console.Write("Enter Price: ");
            double price = double.Parse(Console.ReadLine());

            // ------------------------------
            // สร้าง Object ใหม่ แล้วเก็บลง Array
            // ------------------------------
            products[i] = new Product(id, model, price);

            Console.WriteLine();
        }

        // ------------------------------
        // 3) แสดงสรุปรายการสินค้าทั้งหมด
        // ------------------------------
        Console.WriteLine("=== รายการสินค้าในสต็อก ===\n");

        // Loop แสดงสินค้าทุกชิ้นใน Array
        foreach (Product p in products)
        {
            p.DisplayInfo(); // เรียก Method แสดงข้อมูลสินค้า
        }

        Console.WriteLine("\nกดปุ่มใดก็ได้เพื่อออก...");
        Console.ReadKey();
    }
}