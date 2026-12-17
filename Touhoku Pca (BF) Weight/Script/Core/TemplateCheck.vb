Imports System.Text

''' <summary>
''' Kind of order sheet, told apart by where the parts list stands.
''' </summary>
Public Enum TemplateKind
    ''' <summary>The BF sheet this app writes to.</summary>
    BF
    ''' <summary>The ordinary (non-BF) sheet: its parts list is one row higher, so every part would land on the wrong row.</summary>
    Normal
    ''' <summary>Neither could be recognised.</summary>
    Unknown
End Enum

''' <summary>
''' Checks that a worksheet is the BF template before anything is written. The BF sheet has one more row
''' above the parts list than the ordinary sheet, so each part name sits one row lower.
''' </summary>
Public Module TemplateCheck
    ''' <summary>First row read from the sheet.</summary>
    Public Const FIRST_ROW As Integer = 128

    ''' <summary>Last row read from the sheet.</summary>
    Public Const LAST_ROW As Integer = 155

    ''' <summary>
    ''' Part names (after NFKC, without spaces) and the row they stand on in the BF sheet.
    ''' These are the rows Util.Parts writes to.
    ''' </summary>
    Private ReadOnly Markers As New Dictionary(Of String, Integer) From {
        {"給水用スリーブホルダー", 141},
        {"排水用スリーブホルダー", 142},
        {"結束線", 145},
        {"樹脂スペーサー", 148},
        {"グリッパー", 149},
        {"Uボルト", 150}
    }

    ''' <summary>Fewest markers that must each be found on exactly one row to decide.</summary>
    Private Const MIN_FOUND As Integer = 2

    ''' <summary>
    ''' NFKC (full-width letters become ASCII, half-width katakana become full-width) without white space.
    ''' </summary>
    ''' <param name="text">Cell text.</param>
    ''' <returns>Normalized text, never Nothing.</returns>
    Public Function NormalizeLabel(text As String) As String
        If text Is Nothing Then
            Return ""
        End If
        Dim sb As New StringBuilder(text.Length)
        For Each c In text.Normalize(NormalizationForm.FormKC)
            If Not Char.IsWhiteSpace(c) Then
                sb.Append(c)
            End If
        Next
        Return sb.ToString()
    End Function

    ''' <summary>
    ''' Decide the kind of sheet from the text of rows FIRST_ROW to LAST_ROW.
    ''' BF when every marker found stands on its BF row, Normal when every one stands one row higher.
    ''' A marker found on more than one row is ignored. Anything else is Unknown.
    ''' </summary>
    ''' <param name="rowTexts">Row number to all the text on that row.</param>
    ''' <returns>Kind of sheet.</returns>
    Public Function Classify(rowTexts As IDictionary(Of Integer, String)) As TemplateKind
        If rowTexts Is Nothing Then
            Return TemplateKind.Unknown
        End If
        Dim offsets As New HashSet(Of Integer)
        Dim found = 0
        For Each marker In Markers
            Dim rows As New List(Of Integer)
            For Each row In rowTexts
                If NormalizeLabel(row.Value).Contains(marker.Key) Then
                    rows.Add(row.Key)
                End If
            Next
            If rows.Count = 1 Then
                offsets.Add(rows(0) - marker.Value)
                found += 1
            End If
        Next
        If found < MIN_FOUND OrElse offsets.Count <> 1 Then
            Return TemplateKind.Unknown
        End If
        Select Case offsets.First()
            Case 0
                Return TemplateKind.BF
            Case -1
                Return TemplateKind.Normal
            Case Else
                Return TemplateKind.Unknown
        End Select
    End Function
End Module
