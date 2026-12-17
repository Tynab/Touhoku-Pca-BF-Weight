Imports System.Security.Cryptography
Imports System.Text

''' <summary>
''' Licence key check. Only the SHA-256 of the key is kept in the source.
''' </summary>
Public Module Licence
    ''' <summary>
    ''' SHA-256 (lower-case hex) of the licence key.
    ''' </summary>
    Public Const KEY_SHA256 As String = "bed26f8cab32581732b6a0b665f8c0d15f2d0975c6a8f7f7ca1e8fb6b6c5b67d"

    ''' <summary>
    ''' SHA-256 of a text in UTF-8, as lower-case hex.
    ''' </summary>
    ''' <param name="text">Text.</param>
    ''' <returns>Hex string.</returns>
    Public Function Sha256Hex(text As String) As String
        Using sha = SHA256.Create()
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(text))
            Return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant()
        End Using
    End Function

    ''' <summary>
    ''' Check a licence key typed by the user. Spaces around it are ignored.
    ''' </summary>
    ''' <param name="input">Typed key.</param>
    ''' <returns>True when it matches.</returns>
    Public Function IsValidLicenceKey(input As String) As Boolean
        If String.IsNullOrWhiteSpace(input) Then
            Return False
        End If
        Return String.Equals(Sha256Hex(input.Trim()), KEY_SHA256, StringComparison.Ordinal)
    End Function
End Module
