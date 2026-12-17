# Como testar o jogo na sua Unity

Passo a passo para abrir o projeto no Unity Editor, jogar dentro do Editor e, se quiser, gerar um build para Windows.

> Só quer jogar? A versão da game jam está no [itch.io](https://bolamanx.itch.io/they-cant-see-us), sem precisar da Unity.

## O que você precisa

| Item | Detalhe |
| --- | --- |
| Unity Hub | [unity.com/download](https://unity.com/download) |
| Unity Editor | **`6000.7.0f1`** (a versão exata do projeto, registrada em `ProjectSettings/ProjectVersion.txt`) |
| Módulo | *Windows Build Support* só se for gerar build; para jogar no Editor não é necessário |
| Git | Para clonar o repositório (ou baixe o ZIP pelo botão **Code** do GitHub) |
| Internet | Na primeira abertura, o Unity baixa os pacotes (URP 17.7.0, 2D feature set etc.) |

## Passo a passo

1. **Instale o Unity `6000.7.0f1`.** No Unity Hub, vá em *Installs → Install Editor*. Se a versão não aparecer na lista, abra a aba *Archive* e use o link de download da versão no [arquivo de downloads da Unity](https://unity.com/releases/editor/archive).
2. **Clone o repositório:**

   ```bash
   git clone https://github.com/beperona123/TheyCantSeeUs.git
   ```

3. **Adicione o projeto no Hub.** Em *Projects → Add → Add project from disk*, escolha a **pasta raiz** do clone (a que contém `Assets/`, `Packages/` e `ProjectSettings/`).
4. **Abra com a versão certa.** Confirme que a coluna *Editor Version* mostra `6000.7.0f1` e clique no projeto. Se o Hub oferecer atualizar ou trocar de versão, **não atualize**: o projeto foi validado só nessa versão.
5. **Aguarde a primeira importação.** Sem a pasta `Library/` (ela não é versionada), o Unity reimporta todos os assets e resolve os pacotes. Pode levar alguns minutos; as aberturas seguintes são rápidas.
6. **Abra a cena inicial.** No painel *Project*, abra `Assets/Scenes/Start.unity` com duplo clique.
7. **Ajuste a Game view.** Na aba *Game*, selecione a proporção **16:9** (ou *Full HD 1920x1080*), que é a resolução padrão do projeto.
8. **Pressione Play** (▶ no topo do Editor) e jogue.

## Controles

| Ação | Controle |
| --- | --- |
| Iniciar o jogo (após a abertura) | `Enter` |
| Mover a colônia | `W`, `A`, `S`, `D` ou setas direcionais |
| Direcionar / rotacionar a formiga líder | Ponteiro do mouse |

Clique dentro da Game view antes de jogar para ela receber o teclado e o mouse.

## O que esperar

O fluxo de cenas é `Start` → `Game` → `FinalScene` → de volta a `Start` (detalhes em [`arquitetura.md`](arquitetura.md)). Um teste completo cobre:

- **Abertura:** a tela inicial toca a música e espera o `Enter`.
- **Recrutar:** encoste nos itens recrutáveis para somar formigas à fila (cada uma aumenta a força da colônia).
- **Pisadas:** leia a sombra no chão; só o momento da pisada tira uma formiga. Se a colônia zerar, a cena recarrega.
- **Empurrar:** objetos pesados só se movem quando há formigas suficientes encostadas neles.
- **Final:** no Salão Oval, empurre o objeto até o botão; o painel final aparece alguns segundos depois e a `FinalScene` volta para a abertura.

Para testar uma cena isolada, abra `Assets/Scenes/Game.unity` ou `FinalScene.unity` direto e dê Play. Para testar o fluxo completo, comece sempre pela `Start`, que é a primeira da ordem de build.

## Gerar um build (opcional)

1. Instale o módulo *Windows Build Support* da sua Unity pelo Hub.
2. Em *File → Build Profiles*, selecione **Windows** e confirme que as cenas `Start`, `Game` e `FinalScene` estão na lista (já configuradas em `ProjectSettings/EditorBuildSettings.asset`).
3. Clique em *Build*, escolha uma pasta fora do repositório e execute o `.exe` gerado.

## Problemas comuns

| Sintoma | Causa provável e solução |
| --- | --- |
| O Hub não acha a versão `6000.7.0f1` | Instale-a pelo arquivo de downloads da Unity (passo 1) e reabra o projeto. |
| Erros de pacote na primeira abertura | Falta de internet ou o Package Manager ainda resolvendo; aguarde e use *Window → Package Manager* para conferir se os pacotes foram instalados. |
| Teclado ou mouse não respondem | Clique dentro da Game view. O projeto usa o **Input Manager clássico** (*Project Settings → Player → Active Input Handling*); não altere para o novo Input System. |
| Avisos de upgrade de assets/scripts | Recuse. Trocar a versão da Unity pode alterar `.meta`, cenas e prefabs. |

Se algo diferente do esperado acontecer, abra uma *issue* descrevendo a versão da Unity, o sistema operacional e o passo em que falhou.
