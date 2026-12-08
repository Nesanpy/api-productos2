Public Interface IProductoService

    Function ObtenerTodosAsync(nombre As String) As Task(Of List(Of ProductoRespuestaDto))
    Function ObtenerPorIdAsync(id As Integer) As Task(Of ProductoRespuestaDto)
    Function ObtenerPorCategoriaAsync(categoriaId As Integer) As Task(Of List(Of ProductoRespuestaDto))
    Function CrearAsync(dto As ProductoDto) As Task(Of ProductoRespuestaDto)
    Function ModificarAsync(id As Integer, dto As ProductoDto) As Task(Of ProductoRespuestaDto)
    Function EliminarAsync(id As Integer) As Task

End Interface
