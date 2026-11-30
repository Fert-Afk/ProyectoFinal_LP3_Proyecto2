using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using VENTA_CONTROL_INVENTARIO.Models;

namespace VENTA_CONTROL_INVENTARIO.Data
{
    public class InventoryDBContext : DbContext
    {
        public DbSet<Producto> Productos => Set<Producto>();
        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Proveedor> Proveedores => Set<Proveedor>();
<<<<<<< HEAD
        public DbSet<Marca> Marcas => Set<Marca>();
        public DbSet<Adquisicion> Adquisiciones => Set<Adquisicion>();
        public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<AsignarRol> AsignacionesRol => Set<AsignarRol>();
        public DbSet<Rol> Roles => Set<Rol>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Venta> Ventas => Set<Venta>();

        private static readonly HashSet<string> CreationDateProperties = new(StringComparer.Ordinal)
        {
            "FechaRegistro",
            "FechaVenta",
            "FechaAdquisicion"
        };

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            SetCreationDates();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            SetCreationDates();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void SetCreationDates()
        {
            var registrationDate = DateTime.Now;

            foreach (var entry in ChangeTracker.Entries().Where(entry => entry.State == EntityState.Added))
            {
                foreach (var property in entry.Properties)
                {
                    if (CreationDateProperties.Contains(property.Metadata.Name) &&
                        property.Metadata.ClrType == typeof(DateTime) &&
                        property.CurrentValue is DateTime value &&
                        value == default)
                    {
                        property.CurrentValue = registrationDate;
                    }
                }
            }
        }
=======
>>>>>>> 2b0e932886bcd267f7e80a12d66f934c4c776b86

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .Build();

                var connectionString = config.GetConnectionString("DefaultConnection");

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException("No se encontró la cadena de conexión 'DefaultConnection'.");
                }

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
<<<<<<< HEAD
            modelBuilder.Entity<Adquisicion>()
                .HasKey(adquisicion => new { adquisicion.ProductoId, adquisicion.ProveedorId });

            modelBuilder.Entity<Categoria>()
                .HasOne(categoria => categoria.Usuario)
                .WithMany(usuario => usuario.Categorias)
                .HasForeignKey(categoria => categoria.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
                .HasOne(producto => producto.Categoria)
                .WithMany(categoria => categoria.Productos)
=======
            modelBuilder.Entity<Producto>()
                .HasOne(producto => producto.Categoria)
                .WithMany()
>>>>>>> 2b0e932886bcd267f7e80a12d66f934c4c776b86
                .HasForeignKey(producto => producto.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
<<<<<<< HEAD
                .HasOne(producto => producto.Marca)
                .WithMany(marca => marca.Productos)
                .HasForeignKey(producto => producto.MarcaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Producto>()
                .HasOne(producto => producto.Usuario)
                .WithMany(usuario => usuario.Productos)
                .HasForeignKey(producto => producto.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Marca>()
                .HasOne(marca => marca.Usuario)
                .WithMany(usuario => usuario.Marcas)
                .HasForeignKey(marca => marca.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Adquisicion>()
                .HasOne(adquisicion => adquisicion.Producto)
                .WithMany(producto => producto.Adquisiciones)
                .HasForeignKey(adquisicion => adquisicion.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Adquisicion>()
                .HasOne(adquisicion => adquisicion.Proveedor)
                .WithMany(proveedor => proveedor.Adquisiciones)
                .HasForeignKey(adquisicion => adquisicion.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Adquisicion>()
                .HasOne(adquisicion => adquisicion.Usuario)
                .WithMany(usuario => usuario.Adquisiciones)
                .HasForeignKey(adquisicion => adquisicion.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Proveedor>()
                .HasOne(proveedor => proveedor.Usuario)
                .WithMany(usuario => usuario.Proveedores)
                .HasForeignKey(proveedor => proveedor.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cliente>()
                .HasOne(cliente => cliente.Usuario)
                .WithMany(usuario => usuario.Clientes)
                .HasForeignKey(cliente => cliente.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(venta => venta.Cliente)
                .WithMany(cliente => cliente.Ventas)
                .HasForeignKey(venta => venta.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(venta => venta.Usuario)
                .WithMany(usuario => usuario.Ventas)
                .HasForeignKey(venta => venta.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(detalle => detalle.Venta)
                .WithMany(venta => venta.Detalles)
                .HasForeignKey(detalle => detalle.VentaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(detalle => detalle.Producto)
                .WithMany(producto => producto.DetallesVenta)
                .HasForeignKey(detalle => detalle.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(detalle => detalle.Usuario)
                .WithMany(usuario => usuario.DetallesVenta)
                .HasForeignKey(detalle => detalle.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AsignarRol>()
                .HasOne(asignacion => asignacion.Rol)
                .WithMany(rol => rol.Asignaciones)
                .HasForeignKey(asignacion => asignacion.RolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AsignarRol>()
                .HasOne(asignacion => asignacion.Usuario)
                .WithMany(usuario => usuario.AsignacionesRol)
                .HasForeignKey(asignacion => asignacion.UsuarioId)
=======
                .HasOne(producto => producto.Proveedor)
                .WithMany()
                .HasForeignKey(producto => producto.ProveedorId)
>>>>>>> 2b0e932886bcd267f7e80a12d66f934c4c776b86
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
