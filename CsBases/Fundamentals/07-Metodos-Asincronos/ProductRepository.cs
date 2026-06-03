using CsBases.Fundamentals;

public class ProductRepository
{
    /*public Product GetProduct(int id)
    {
        return new Product("Producto Simulado", 500);
    }*/

    public async Task<Product> GetProduct(int id)
    {
        // Simulamos una operación de larga duración
        WriteLine("Obteniendo producto...");
        await Task.Delay(2000);
        return new Product("Producto Simulado", 500);
    }
}