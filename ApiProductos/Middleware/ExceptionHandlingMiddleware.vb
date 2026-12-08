Imports Microsoft.AspNetCore.Http
Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.Extensions.Logging

Public Class ExceptionHandlingMiddleware

    Private ReadOnly siguiente As RequestDelegate
    Private ReadOnly logger As ILogger(Of ExceptionHandlingMiddleware)

    Public Sub New(siguiente As RequestDelegate, logger As ILogger(Of ExceptionHandlingMiddleware))
        Me.siguiente = siguiente
        Me.logger = logger
    End Sub

    Public Async Function InvokeAsync(context As HttpContext) As Task
        Dim fallo As Exception = Nothing

        Try
            Await siguiente(context)
        Catch ex As Exception
            fallo = ex
        End Try

        If fallo Is Nothing Then Return

        Dim status As Integer
        Dim titulo As String
        Dim detalle As String

        If TypeOf fallo Is NotFoundException Then
            status = StatusCodes.Status404NotFound
            titulo = "Recurso no encontrado"
            detalle = fallo.Message
        ElseIf TypeOf fallo Is ConflictException Then
            status = StatusCodes.Status409Conflict
            titulo = "Conflicto con una regla de negocio"
            detalle = fallo.Message
        Else
            logger.LogError(fallo, "Error no controlado en {Metodo} {Ruta}", context.Request.Method, context.Request.Path)
            status = StatusCodes.Status500InternalServerError
            titulo = "Error interno del servidor"
            detalle = "Ocurrió un error inesperado. Intente nuevamente más tarde."
        End If

        Await Responder(context, status, titulo, detalle)
    End Function

    Private Shared Async Function Responder(context As HttpContext, status As Integer, titulo As String, detalle As String) As Task
        If context.Response.HasStarted Then Return

        context.Response.Clear()
        context.Response.StatusCode = status

        Dim problema As New ProblemDetails With {
            .Status = status,
            .Title = titulo,
            .Detail = detalle,
            .Instance = context.Request.Path
        }

        Await context.Response.WriteAsJsonAsync(problema)
    End Function

End Class
