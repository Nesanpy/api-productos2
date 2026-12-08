Public Interface IProductoRepository

    Function ObtenerTodosAsync(nombre As String) As Task(Of List(Of Producto))
    Function ObtenerPorIdAsync(id As Integer) As Task(Of Producto)
    Function ObtenerPorCategoriaAsync(categoriaId As Integer) As Task(Of List(Of Producto))
    Function ExisteNombreAsync(nombre As String, excluirId As Integer) As Task(Of Boolean)
    Function AgregarAsync(producto As Producto) As Task
    Function ModificarAsync(producto As Producto) As Task
    Function EliminarAsync(producto As Producto) As Task

End Interface
