Public Interface ICategoriaRepository

    Function ObtenerTodasAsync() As Task(Of List(Of Categoria))
    Function ObtenerPorIdAsync(id As Integer) As Task(Of Categoria)
    Function ExisteAsync(id As Integer) As Task(Of Boolean)

End Interface
