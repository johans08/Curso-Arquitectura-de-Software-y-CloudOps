namespace Clase1.Api.Models;

// Clase base abstracta: representa algo comun para cualquier elemento del catalogo.
// No se instancia directamente; sirve como molde para clases hijas como Product.
public abstract class CatalogItem
{
    protected CatalogItem(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    // private set protege el estado: otros objetos pueden leer el Id y Name,
    // pero no pueden cambiarlos directamente desde afuera.
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    // Metodo protegido: solo CatalogItem o sus clases hijas pueden cambiar el nombre.
    protected void Rename(string name)
    {
        Name = name;
    }
}
