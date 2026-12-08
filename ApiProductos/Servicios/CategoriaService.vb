Public Class CategoriaService
    Implements ICategoriaService

    Private ReadOnly repository As ICategoriaRepository

    Public Sub New(repository As ICategoriaRepository)
        Me.repository = repository
    End Sub

    Public Async Function ObtenerTodasAsync() As Task(Of List(Of CategoriaRespuestaDto)) Implements ICategoriaService.ObtenerTodasAsync
        Dim categorias = Await repository.ObtenerTodasAsync()
        Return categorias.Select(Function(c) New CategoriaRespuestaDto With {
            .Id = c.Id,
            .Nombre = c.Nombre,
            .Descripcion = c.Descripcion
        }).ToList()
    End Function

End Class
