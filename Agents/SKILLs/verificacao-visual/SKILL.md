---
name: verificacao-visual
description: Inspecionar a UI (.NET 8 WinForms) do Apps Monitor sem um humano — renderizando a janela/cards para PNG e lendo a imagem. Use ao mexer em layout, cores, tema, cards ou overlays.
---

# Verificação visual (offscreen → PNG)

**Especialização:** .NET 8 · WinForms · **System.Drawing (GDI+)** — pintura custom (`OnPaint`), `Control.DrawToBitmap`, `PrintWindow`. `AutoScaleMode.None` (pixels literais).

Nas sessões de agente não há humano olhando a janela nem designer do VS. Para conferir uma mudança visual, renderize para PNG e **leia a imagem**.

## Padrão: substituir `Program.cs` por um harness temporário
> ⚠️ **Sempre restaure o `Program.cs`** ao terminar (ver `Agents/Claude.md`).

### A) Form inteiro (marca, toolbar, summary, lista)
```csharp
var f = new FormMain {
    StartPosition = FormStartPosition.Manual, Location = new Point(-2000,-2000), ShowInTaskbar = false
};
f.Show(); Application.DoEvents(); f.Refresh(); Application.DoEvents();
using var bmp = new Bitmap(f.ClientSize.Width, f.ClientSize.Height);
f.DrawToBitmap(bmp, new Rectangle(Point.Empty, f.ClientSize));
bmp.Save(@"<scratchpad>\preview.png", System.Drawing.Imaging.ImageFormat.Png);
f.Close();
```
Para popular a lista, semeie `config.json`/`prefs.json` via `AppConfigRepository`/`PreferenciasRepository` **antes** de abrir o form, e apague depois.

### B) Só cards (`AppItemControl`)
Coloque os cards num `FlowLayoutPanel` dentro de um `Form` offscreen, `f.Show()`, `DoEvents`, e `flow.DrawToBitmap(...)`. Chame `card.AtualizarStatus(encontradas, EstadoApp.X, execEncontrado)` para forçar cada estado.

### C) Overlays (adicionar / config) — **gotcha**
`Form.DrawToBitmap` pinta os filhos na ordem da coleção e **inverte a sobreposição** — o overlay (que na tela fica por cima) some na captura da tela cheia. Solução: capture **só o painel do overlay**:
```csharp
panelOverlay.Visible = true; panelOverlay.BringToFront(); // + centralizar
using var bmp = new Bitmap(panelOverlay.Width, panelOverlay.Height);
panelOverlay.DrawToBitmap(bmp, new Rectangle(0,0,panelOverlay.Width, panelOverlay.Height));
```

### D) Janela REAL em execução (título/taskbar, ícone)
Rode o `.exe` e capture via `PrintWindow` (funciona mesmo com a janela atrás de outras — `CopyFromScreen` pega a janela errada por foreground-lock). Use flag `2` (PW_RENDERFULLCONTENT). Exemplo de PowerShell foi usado no projeto; P/Invoke: `PrintWindow(hwnd, hdc, 2)` sobre um `Graphics` da bitmap.

## Regras
- Salve os PNGs no diretório de scratchpad da sessão, não no repo.
- `AutoScaleMode.None`: o que você coordena em pixel é o que aparece. Se algo ancorado à direita sumir, confira o `Width` de design do painel pai (=584).
