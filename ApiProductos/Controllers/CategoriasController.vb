Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc

<ApiController>
<Route("api/[controller]")>
Public Class CategoriasController
    Inherits ControllerBase

    Private ReadOnly servicio As ICategoriaService

    Public Sub New(servicio As ICategoriaService)
        Me.servicio = servicio
    End Sub

    <HttpGet>
    <ProducesResponseType(GetType(List(Of CategoriaRespuestaDto)), StatusCodes.Status200OK)>
    Public Async Function ObtenerTodas() As Task(Of IActionResult)
        Return Ok(Await servicio.ObtenerTodasAsync())
    End Function

End Class
