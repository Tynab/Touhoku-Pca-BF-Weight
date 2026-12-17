Imports Microsoft.VisualStudio.TestTools.UnitTesting

<TestClass>
Public Class TemplateCheckTests
    Private Shared Function Sheet(shift As Integer, Optional uBolt As String = "Ｕボルト (ｾｯﾄ)") As Dictionary(Of Integer, String)
        Dim rows As New Dictionary(Of Integer, String)
        For r = FIRST_ROW To LAST_ROW
            rows(r) = ""
        Next
        rows(141 + shift) = "給水用スリーブホルダー・D10用 (箱)"
        rows(142 + shift) = "排水用スリーブホルダー・D10用 (箱) 50ﾊﾟｲ"
        rows(145 + shift) = "結束線メッキ450 (ｹｰｽ) 20kg"
        rows(148 + shift) = "樹脂スペーサー (個)"
        rows(149 + shift) = "グリッパーM12アンカー用D16 (箱)"
        rows(150 + shift) = uBolt
        Return rows
    End Function

    <TestMethod>
    Public Sub BFSheet_IsBF()
        Assert.AreEqual(TemplateKind.BF, Classify(Sheet(0)))
    End Sub

    <TestMethod>
    Public Sub OrdinarySheet_IsNormal()
        Assert.AreEqual(TemplateKind.Normal, Classify(Sheet(-1)))
    End Sub

    <TestMethod>
    Public Sub HalfWidthAndSpaces_AreAccepted()
        Assert.AreEqual(TemplateKind.BF, Classify(Sheet(0, "U ボルト")))
        Assert.AreEqual("Uボルト(セット)", NormalizeLabel("Ｕボルト (ｾｯﾄ)"))
    End Sub

    <TestMethod>
    Public Sub OtherLayouts_AreUnknown()
        Assert.AreEqual(TemplateKind.Unknown, Classify(Sheet(2)))
        Assert.AreEqual(TemplateKind.Unknown, Classify(New Dictionary(Of Integer, String)))
        Assert.AreEqual(TemplateKind.Unknown, Classify(Nothing))
    End Sub

    <TestMethod>
    Public Sub MixedRows_AreUnknown()
        Dim rows = Sheet(0)
        rows(144) = rows(145)
        rows(145) = ""
        rows(147) = rows(148)
        rows(148) = ""
        Assert.AreEqual(TemplateKind.Unknown, Classify(rows))
    End Sub

    <TestMethod>
    Public Sub TooFewNames_AreUnknown()
        Dim rows As New Dictionary(Of Integer, String) From {{145, "結束線"}}
        Assert.AreEqual(TemplateKind.Unknown, Classify(rows))
    End Sub

    <TestMethod>
    Public Sub NameOnTwoRows_IsIgnored()
        Dim rows = Sheet(0)
        rows(130) = "結束線 (メモ)"
        Assert.AreEqual(TemplateKind.BF, Classify(rows))
    End Sub
End Class
