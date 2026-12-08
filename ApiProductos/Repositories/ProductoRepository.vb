Imports Microsoft.EntityFrameworkCore

Public Class ProductoRepository
    Implements IProductoRepository

    Private ReadOnly contexto As AppDbContext

    Public Sub New(contexto As AppDbContext)
        Me.contexto = contexto
    End Sub

    Public Async Function ObtenerTodosAsync(nombre As String) As Task(Of List(Of Producto)) Implements IProductoRepository.ObtenerTodosAsync
        Dim consulta As IQueryable(Of Producto) = contexto.Productos.AsNoTracking().Include(Function(p) p.Categoria)

        If Not String.IsNullOrWhiteSpace(nombre) Then
            Dim filtro = nombre.Trim()
            consulta = consulta.Where(Function(p) p.Nombre.Contains(filtro))
        End If

        Return Await consulta.OrderBy(Function(p) p.Id).ToListAsync()
    End Function

    Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of Producto) Implements IProductoRepository.ObtenerPorIdAsync
        Return Await contexto.Productos _
            .Include(Function(p) p.Categoria) _
            .FirstOrDefaultAsync(Function(p) p.Id = id)
    End Function

    Public Async Function ObtenerPorCategoriaAsync(categoriaId As Integer) As Task(Of List(Of Producto)) Implements IProductoRepository.ObtenerPorCategoriaAsync
        Return Await contexto.Productos.AsNoTracking() _
            .Include(Function(p) p.Categoria) _
            .Where(Function(p) p.CategoriaId = categoriaId) _
            .OrderBy(Function(p) p.Id) _
            .ToListAsync()
    End Function

    Public Async Function ExisteNombreAsync(nombre As String, excluirId As Integer) As Task(Of Boolean) Implements IProductoRepository.ExisteNombreAsync
        Dim normalizado = nombre.Trim().ToLower()
        Return Await contexto.Productos.AnyAsync(
            Function(p) p.Id <> excluirId AndAlso p.Nombre.ToLower().Equals(normalizado))
    End Function

    Public Async Function AgregarAsync(producto As Producto) As Task Implements IProductoRepository.AgregarAsync
        contexto.Productos.Add(producto)
        Await contexto.SaveChangesAsync()
    End Function

    Public Async Function ModificarAsync(producto As Producto) As Task Implements IProductoRepository.ModificarAsync
        contexto.Productos.Update(producto)
        Await contexto.SaveChangesAsync()
    End Function

    Public Async Function EliminarAsync(producto As Producto) As Task Implements IProductoRepository.EliminarAsync
        contexto.Productos.Remove(producto)
        Await contexto.SaveChangesAsync()
    End Function

End Class
