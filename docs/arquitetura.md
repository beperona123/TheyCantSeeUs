# Arquitetura

Visão técnica de **they cAN'T see Us**: fluxo de cenas, organização do projeto e convenções de código. Para o comportamento de cada sistema, veja [`sistemas.md`](sistemas.md).

## Visão geral

| Item | Valor |
| --- | --- |
| Engine | Unity `6000.7.0f1` (`ProjectSettings/ProjectVersion.txt`) |
| Renderização | URP 17.7.0 com o pacote `com.unity.feature.2d` (`Packages/manifest.json`) |
| Linguagem | C#, namespace `TheyCantSeeUs`, assembly `TheyCantSeeUs.asmdef` |
| Entrada | Input Manager legado (`Input.GetAxis`, `Input.GetKeyDown`; `activeInputHandler: 0`) |
| Backend / rede | Nenhum. Jogo singleplayer local |
| Pipeline de CI | Nenhum no repositório |

## Fluxo de cenas

A ordem de build é `Start` → `Game` → `FinalScene` (`ProjectSettings/EditorBuildSettings.asset`). Os nomes das cenas ficam em `GameConstants.Scenes`.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="media/scenes-pt-dark.svg">
  <img src="media/scenes-pt-light.svg" alt="Fluxo de cenas: Start leva a Game com Enter, Game leva a FinalScene pelo gatilho final, FinalScene volta a Start ao fim da animação" width="100%">
</picture>

</div>

| Transição | Quem dispara | Script |
| --- | --- | --- |
| `Start` → `Game` | `Enter`, liberado após `delayBeforeTransition`; fade para preto e espera de 3 s antes de carregar | `SceneController` |
| `Game` → `FinalScene` | Colisor com a tag `Player` entra no gatilho de saída | `FinalLevelTrigger` |
| `FinalScene` → `Start` | Animation Event ao fim de `Assets/Animations/End.anim` | `BackToStart` |
| Cena atual → ela mesma | A colônia chega a zero formigas (após `timeToRestart` segundos) | `Ant` |

Na `FinalScene`, o painel final só aparece 4 s depois que um objeto com a tag `Pushable` entra no gatilho do botão (`ColisaoComPlayer`); nesse momento o jogador é desativado.

### Scripts por cena

| Cena | Scripts diretos na cena |
| --- | --- |
| `Start` | `SceneController`, `FirstTrack`, `CanvasControl`, `FadeInLogo` |
| `Game` | `Ant`, `CameraController`, `FadeController`, `FinalLevelTrigger` |
| `FinalScene` | `Ant`, `FadeController`, `ColisaoComPlayer`, `BackToStart` |

`Shoe`, `WalkingShoe`, `WalkingPerson`, `WalkingPersonSpawner`, `Pushable` e `AntFollower` chegam à cena por prefabs.

## Estrutura de `Assets/`

| Pasta | Conteúdo |
| --- | --- |
| `Scenes/` | `Start`, `Game`, `FinalScene` |
| `Scripts/` | 17 scripts C# e a `TheyCantSeeUs.asmdef` |
| `PreFabs/` | Formigas, açúcar, fresta, `Obstacles/`, `Pushables/`, `Hazards/` |
| `Animations/` | Controllers e clipes (formiga, sapatos, saltos altos, tênis, final) |
| `Sprites/`, `Tilesets/` | Arte 2D e paletas de tiles |
| `Audio/`, `AudioStartScreen/` | Música, efeitos e clique de botão |
| `Settings/`, `UI Toolkit/` | Configuração do URP e arquivos de UI Toolkit |

## Convenções de código

- **Assembly própria:** todos os scripts ficam em `Assets/Scripts/` sob `TheyCantSeeUs.asmdef` (sem referências externas, `autoReferenced: true`).
- **Constantes centralizadas:** `GameConstants` reúne tags (`Tags`), nomes de cena (`Scenes`), hashes de parâmetros do Animator (`AnimatorParams`) e de estados (`AnimatorStates`), evitando strings soltas e alocações por frame.
- **Componentes em cache:** referências a `Animator`, `Rigidbody2D`, `AudioSource` e afins são obtidas em `Awake`; `WaitForSeconds` é criado uma vez.
- **Campos serializados:** parâmetros de balanceamento (velocidades, tempos, formigas necessárias) ficam em `[SerializeField]` e são ajustados no Inspector das cenas e prefabs, não no código.

### Ciclo de atualização

| Callback | O que roda |
| --- | --- |
| `Update` | Leitura de teclado e mouse, animações e áudio da formiga, fades de UI, teclas `Enter` nas telas |
| `FixedUpdate` | Movimento e rotação físicos da formiga, máquina de estados de `Shoe` |
| `LateUpdate` | `CameraController` segue a formiga depois da física |
| Corrotinas | Ciclo de `WalkingShoe`, tempos de reinício, açúcar e fades |

### Eventos de animação

Alguns métodos públicos existem para serem chamados por Animation Events nos clipes: `BackToStart.GoBackToStart` (fim de `End.anim`) e `WalkingShoe.SetOnTheGroundState` (fim dos clipes de pisada `highHeel_stomp`, `shoe1_Stomp` e `sneakers_Stomp`). Renomear esses métodos exige atualizar os clipes no Unity Editor.
