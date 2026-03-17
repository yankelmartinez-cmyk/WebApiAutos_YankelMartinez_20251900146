namespace WebApiAutos_YankelMartinez_20251900146.Features.Autos.DomainServices
{
    public class AutosDomainService
    {
        public void ValidarAuto(string? nombre, string? descripcion, int categoriaId)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("El nombre del auto es obligatorio.");

            if (string.IsNullOrWhiteSpace(descripcion))
                throw new Exception("La descripción del auto es obligatoria.");

            if (categoriaId <= 0)
                throw new Exception("Debe seleccionar una categoría válida.");
        }

        public void ValidarCategoria(string? nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new Exception("El nombre de la categoría es obligatorio.");
        }
    }
}