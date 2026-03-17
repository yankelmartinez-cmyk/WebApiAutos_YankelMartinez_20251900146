namespace WebApiAutos_YankelMartinez_20251900146.Entities
{
    public class Auto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public int CategoriaId { get; set; }
        public bool Activo { get; set; }
    }
}