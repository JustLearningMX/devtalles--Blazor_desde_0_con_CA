using CsBases.Fundamentals;

class Program
{
    static async Task Main()
    {

        /*var laptop = new Product("Laptop", 999.99m);
        WriteLine(laptop.GetDescription());
        var soporte = new ServiceProduct("Soporte Técnico", 199.99m, 30);
        WriteLine(soporte.GetDescription());*/

        //Patron adapter
        /*var product = new Product("Smartphone", 499.99m);
        var productDto = ProductAdapter.ToDto(product);
        WriteLine($"Product DTO: Name={productDto.Name}, Price={productDto.Price:C}, Código={productDto.Code}");*/

        //Inyección de dependencias
        /*ILabelService labelService = new LabelService();
        var manager = new ProductManager(labelService);
        var monitor = new Product("Monitor", 299.99m);
        var installation = new ServiceProduct("Instalación de monitor", 149.99m, 15);
        manager.PrintProductLabel(monitor);
        manager.PrintProductLabel(installation);*/

        //Métodos asíncronos
        var firstProduct = await new ProductRepository().GetProduct(1);
        firstProduct.Description = "Test";
        AttributeProcessor.ApplyUpperCase(firstProduct);
        WriteLine($"Producto obtenido: {firstProduct.Name}, Precio: {firstProduct.Price:C}, Descripción: {firstProduct.Description}");
    }
}
