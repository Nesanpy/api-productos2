Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

<ApiController>
<Route("api/[controller]")>
Public Class ProductosController
    Inherits ControllerBase

    Private ReadOnly servicio As IProductoService

    Public Sub New(servicio As IProductoService)
        Me.servicio = servicio
    End Sub

    <HttpGet>
    <ProducesResponseType(GetType(List(Of ProductoRespuestaDto)), StatusCodes.Status200OK)>
    Public Async Function ObtenerTodos(<FromQuery> Optional nombre As String = Nothing) As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerTodosAsync(nombre))
    End Function

    <HttpGet("{id:int}")>
    <ProducesResponseType(GetType(ProductoRespuestaDto), StatusCodes.Status200OK)>
    <ProducesResponseType(StatusCodes.Status404NotFound)>
    Public Async Function ObtenerPorId(id As Integer) As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerPorIdAsync(id))
    End Function

    <HttpGet("~/api/producto/categoria/{categoriaId:int}")>
    <HttpGet("categoria/{categoriaId:int}")>
    <ProducesResponseType(GetType(List(Of ProductoRespuestaDto)), StatusCodes.Status200OK)>
    <ProducesResponseType(StatusCodes.Status404NotFound)>
    Public Async Function ObtenerPorCategoria(categoriaId As Integer) As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerPorCategoriaAsync(categoriaId))
    End Function

    <HttpPost>
    <ProducesResponseType(GetType(ProductoRespuestaDto), StatusCodes.Status201Created)>
    <ProducesResponseType(StatusCodes.Status400BadRequest)>
    <ProducesResponseType(StatusCodes.Status404NotFound)>
    <ProducesResponseType(StatusCodes.Status409Conflict)>
    Public Async Function Crear(<FromBody> dto As ProductoDto) As Task(Of IActionResult)
        Dim creado = Await servicio.CrearAsync(dto)
        Return CreatedAtAction(NameOf(ObtenerPorId), New With {.id = creado.Id}, creado)
    End Function

    <HttpPut("{id:int}")>
    <ProducesResponseType(GetType(ProductoRespuestaDto), StatusCodes.Status200OK)>
    <ProducesResponseType(StatusCodes.Status400BadRequest)>
    <ProducesResponseType(StatusCodes.Status404NotFound)>
    <ProducesResponseType(StatusCodes.Status409Conflict)>
    Public Async Function Modificar(id As Integer, <FromBody> dto As ProductoDto) As Task(Of IActionResult)
        Return Ok(Await servicio.ModificarAsync(id, dto))
    End Function

    <HttpDelete("{id:int}")>
    <ProducesResponseType(StatusCodes.Status204NoContent)>
    <ProducesResponseType(StatusCodes.Status404NotFound)>
    Public Async Function Eliminar(id As Integer) As Task(Of IActionResult)
        Await servicio.EliminarAsync(id)
        Return NoContent()
    End Function

End Class
