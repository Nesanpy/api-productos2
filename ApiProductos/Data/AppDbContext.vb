Imports Microsoft.EntityFrameworkCore

Public Class AppDbContext
    Inherits DbContext

    Public Sub New(options As DbContextOptions(Of AppDbContext))
        MyBase.New(options)
    End Sub

    Public Property Categorias As DbSet(Of Categoria)
    Public Property Productos As DbSet(Of Producto)

    Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
        MyBase.OnModelCreating(modelBuilder)

        modelBuilder.Entity(Of Categoria)(
            Sub(e)
                e.ToTable("Categorias")
                e.HasKey(Function(c) c.Id)
                e.Property(Function(c) c.Nombre).IsRequired().HasMaxLength(50)
                e.Property(Function(c) c.Descripcion).HasMaxLength(200)
                e.HasIndex(Function(c) c.Nombre).IsUnique()
                e.HasData(
                    New Categoria With {.Id = 1, .Nombre = "Periféricos", .Descripcion = "Mouse, teclados y similares"},
                    New Categoria With {.Id = 2, .Nombre = "Computadoras", .Descripcion = "Laptops y monitores"},
                    New Categoria With {.Id = 3, .Nombre = "Software", .Descripcion = "Licencias y programas"})
            End Sub)

        modelBuilder.Entity(Of Producto)(
            Sub(e)
                e.ToTable("Productos")
                e.HasKey(Function(p) p.Id)
                e.Property(Function(p) p.Nombre).IsRequired().HasMaxLength(100)
                e.Property(Function(p) p.Descripcion).HasMaxLength(200)
                e.Property(Function(p) p.Precio).HasPrecision(10, 2)
                e.HasIndex(Function(p) p.Nombre).IsUnique()
                e.HasOne(Function(p) p.Categoria) _
                    .WithMany(Function(c) c.Productos) _
                    .HasForeignKey(Function(p) p.CategoriaId) _
                    .OnDelete(DeleteBehavior.Restrict)
                e.HasData(
                    New Producto With {.Id = 1, .Nombre = "Mouse inalámbrico", .Descripcion = "Mouse óptico 2.4 GHz", .Precio = 85000D, .Stock = 25, .FechaRegistro = New DateTime(2026, 12, 8), .CategoriaId = 1},
                    New Producto With {.Id = 2, .Nombre = "Teclado mecánico", .Descripcion = "Switches rojos", .Precio = 320000D, .Stock = 10, .FechaRegistro = New DateTime(2026, 12, 8), .CategoriaId = 1},
                    New Producto With {.Id = 3, .Nombre = "Laptop 14", .Descripcion = "8 GB RAM, 256 GB SSD", .Precio = 3200000D, .Stock = 4, .FechaRegistro = New DateTime(2026, 12, 8), .CategoriaId = 2},
                    New Producto With {.Id = 4, .Nombre = "Monitor 24", .Descripcion = "Full HD 75 Hz", .Precio = 950000D, .Stock = 5, .FechaRegistro = New DateTime(2026, 12, 8), .CategoriaId = 2})
            End Sub)
    End Sub

End Class
