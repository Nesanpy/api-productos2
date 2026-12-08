Imports Microsoft.EntityFrameworkCore

Public Class CategoriaRepository
    Implements ICategoriaRepository

    Private ReadOnly contexto As AppDbContext

    Public Sub New(contexto As AppDbContext)
        Me.contexto = contexto
    End Sub

    Public Async Function ObtenerTodasAsync() As Task(Of List(Of Categoria)) Implements ICategoriaRepository.ObtenerTodasAsync
        Return Await contexto.Categorias.AsNoTracking().OrderBy(Function(c) c.Id).ToListAsync()
    End Function

    Public Async Function ObtenerPorIdAsync(id As Integer) As Task(Of Categoria) Implements ICategoriaRepository.ObtenerPorIdAsync
        Return Await contexto.Categorias.FirstOrDefaultAsync(Function(c) c.Id = id)
    End Function

    Public Async Function ExisteAsync(id As Integer) As Task(Of Boolean) Implements ICategoriaRepository.ExisteAsync
        Return Await contexto.Categorias.AnyAsync(Function(c) c.Id = id)
    End Function

End Class
