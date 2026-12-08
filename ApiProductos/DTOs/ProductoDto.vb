Imports System.ComponentModel.DataAnnotations

Public Class ProductoDto

    <Required(ErrorMessage:="El nombre es obligatorio.")>
    <StringLength(100, ErrorMessage:="El nombre no puede superar los 100 caracteres.")>
    Public Property Nombre As String = String.Empty

    <StringLength(200, ErrorMessage:="La descripción no puede superar los 200 caracteres.")>
    Public Property Descripcion As String

    <Range(0.01, 99999999.99, ErrorMessage:="El precio debe ser mayor que cero.")>
    Public Property Precio As Decimal

    <Range(0, Integer.MaxValue, ErrorMessage:="El stock no puede ser negativo.")>
    Public Property Stock As Integer

    <Range(1, Integer.MaxValue, ErrorMessage:="La categoría es obligatoria.")>
    Public Property CategoriaId As Integer

End Class
