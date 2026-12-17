<div align="center">

![they cAN'T see Us](docs/media/banner.png)

**Conduza uma colônia de formigas invisíveis sob os pés dos gigantes — desvie das sombras, ganhe força e mude o destino do mundo.**

**Português** | [English](README.en.md)

[![Jogue no itch.io](https://img.shields.io/badge/itch.io-jogue%20agora-C63028?style=flat-square&logo=itchdotio&logoColor=F4F6FB&labelColor=131D38)](https://bolamanx.itch.io/they-cant-see-us)

![Unity](https://img.shields.io/badge/Unity-6000.7.0f1-1E408C?style=flat-square&logo=unity&logoColor=F4F6FB&labelColor=131D38)
![C#](https://img.shields.io/badge/C%23-linguagem-1E408C?style=flat-square&labelColor=131D38)
![Windows](https://img.shields.io/badge/plataforma-Windows-1E408C?style=flat-square&labelColor=131D38)
![Gênero](https://img.shields.io/badge/g%C3%AAnero-Aventura%20%2F%20Puzzle%202D-C63028?style=flat-square&labelColor=131D38)
![Jogadores](https://img.shields.io/badge/jogadores-Singleplayer-C63028?style=flat-square&labelColor=131D38)

[Sobre o jogo](#sobre-o-jogo) · [Galeria](#galeria) · [Arquitetura](#arquitetura) · [Decisões técnicas](#decisões-técnicas) · [Créditos](#créditos)

</div>

## Índice

- [Sobre o jogo](#sobre-o-jogo)
- [Galeria](#galeria)
- [Principais sistemas](#principais-sistemas)
- [Como jogar](#como-jogar)
- [Arquitetura](#arquitetura)
- [Decisões técnicas](#decisões-técnicas)
- [Explorar o código](#explorar-o-código)
- [Créditos](#créditos)
- [Licença](#licença)

## Sobre o jogo

**they cAN'T see Us** é um jogo 2D top-down de aventura e puzzle singleplayer desenvolvido em **Unity** e **C#**. Você controla uma formiga líder que sai de uma fresta na parede para atravessar um ambiente gigantesco onde humanos caminham sem perceber sua presença — recrutando novas formigas, evitando pisadas mortais e empurrando objetos pesados até alcançar o Salão Oval.

O projeto nasceu na **Abyssal's Pixel Game Jam #7** (tema *"No one sees you"*) pela dupla **BG Studios** — **Bernardo Perona** (programação e level design) e **Guilherme Souza** (arte e som) — e foi posteriormente migrado para **Unity `6000.7.0f1`** com refatoração de código e padronização de repositório para portfólio.

## Galeria

<div align="center">

<img src="docs/media/gameplay.gif" width="100%" alt="Gameplay de they cAN'T see Us com a colônia caminhando pelo tapete entre sapatos, açúcar e objetos empurráveis">

<img src="docs/media/gameplay-colony.jpg" width="49%" alt="Colônia de formigas saindo da fresta na parede para o tapete"> <img src="docs/media/gameplay-action.jpg" width="49%" alt="Colônia desviando da sombra gigante de um sapato">
<img src="docs/media/03-recruit-push.jpg" width="49%" alt="Colônia explorando trecho com açúcar, borracha, sapato e bolas de papel"> <img src="docs/media/final-scene.jpg" width="49%" alt="Cena final no Salão Oval com o botão vermelho">

</div>

## Principais sistemas

- **Movimentação e mira direcional:** a formiga líder avança e recua com velocidades distintas enquanto gira suavemente na direção do ponteiro do mouse.
- **Crescimento dinâmico da colônia:** recrutar formigas dispersas pelo mapa adiciona seguidoras em fila, aumenta a massa física e expande o colisor do grupo proporcionalmente.
- **Ameaças por telegrafia de sombra:** sapatos patrulhando e pedestres em movimento formam sombras crescentes no chão antes de pisar, permitindo leitura de timing e esquiva.
- **Pedestres com passos alternados:** um coordenador sincroniza o ciclo de dois sapatos (esquerda e direita) em sequência de sombra, descida, impacto e subida.
- **Objetos empurráveis por limiar de força:** bloqueios físicos permanecem travados como corpos cinemáticos até que a colônia atinja o número mínimo de formigas necessário para movê-los.
- **Efeitos de cenário:**
  - Obstáculos no tapete reduzem temporariamente a velocidade de deslocamento ao atravessá-los.
  - Cubos de açúcar concedem um impulso temporário de velocidade para cruzar trechos perigosos.
- **Transições de tela e áudio:** fades de tela e de trilha sonora conduzem a entrada da abertura, o recrutamento/perda de formigas e a sequência final no Salão Oval.

## Como jogar

**Jogue agora:** a versão da game jam está disponível no [itch.io](https://bolamanx.itch.io/they-cant-see-us).

O jogo também pode ser executado diretamente no **Unity Editor `6000.7.0f1`** ou em um build Standalone para **Windows** — veja o [passo a passo para testar na sua Unity](docs/como-testar.md).

| Ação | Controle |
| --- | --- |
| Iniciar o jogo (após a abertura) | `Enter` |
| Mover a colônia | `W`, `A`, `S`, `D` ou setas direcionais |
| Direcionar / rotacionar a formiga líder | Ponteiro do mouse |

Explore o tapete, leia as sombras no chão antes de cada pisada, recrute mais formigas para ganhar força e empurre os objetos pesados que bloqueiam o caminho até o Salão Oval.

## Arquitetura

O projeto segue a estrutura modular de cenas do Unity (`Start` -> `Game` -> `FinalScene`), com os scripts de gameplay isolados em uma Assembly Definition própria e constantes centralizadas para tags, nomes de cena e parâmetros de animação.

### Game loop

O jogador sai da fresta na parede controlando a formiga líder, observa as sombras dos sapatos no tapete para desviar das pisadas, recruta formigas espalhadas pelo cenário para aumentar a força da colônia, usa cubos de açúcar para cruzar zonas de risco, empurra objetos pesados que exigem um número mínimo de formigas e chega ao Salão Oval para acionar a sequência final.

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/media/gameloop-pt-dark.svg">
  <img src="docs/media/gameloop-pt-light.svg" alt="Ciclo principal de they cAN'T see Us: sair da fresta, desviar de passos, recrutar formigas, coletar açúcar, empurrar objetos e alcançar o final" width="100%">
</picture>

</div>

Quando um sapato em estado de impacto atinge a colônia, a última formiga seguidora é destacada com animação de derrota e devolvida ao seu ponto original no mapa após um breve fade; se a colônia chegar a zero formigas, a cena atual reinicia automaticamente.

### Como os sistemas conversam

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/media/systems-pt-dark.svg">
  <img src="docs/media/systems-pt-light.svg" alt="Entrada, obstáculos e sapatos alimentam a colônia, que verifica a força dos objetos empurráveis e aciona fades e cenas" width="100%">
</picture>

</div>

Os detalhes de cada sistema e das cenas estão em [`docs/sistemas.md`](docs/sistemas.md) e [`docs/arquitetura.md`](docs/arquitetura.md).

## Decisões técnicas

- **Separação entre entrada e física:** a leitura de teclado e da posição do mouse acontece no ciclo de frame, enquanto o deslocamento e a rotação física rodam no passo fixo da simulação.
- **Câmera sincronizada após a física:** o acompanhamento da formiga líder executa após a atualização física para eliminar tremulação entre quadros.
- **Centralização de identificadores:** tags, nomes de cena e hashes de animação ficam reunidos em uma camada única de constantes, evitando comparações por texto a cada frame.
- **Corpo cinemático sob demanda:** objetos pesados permanecem travados com contatos cinemáticos completos até que o grupo atinja a contagem mínima de formigas, liberando física dinâmica apenas quando podem ser movidos.
- **Migração para Unity 6.7:** o projeto foi atualizado de `2022.3.9f1` para `6000.7.0f1` adotando as APIs atuais de física 2D (`linearVelocity` e `bodyType`) e uma Assembly Definition dedicada para isolar a compilação dos scripts.
- **Eventos de animação preservados:** os gatilhos de término de pisada e retorno à tela inicial continuam integrados às timelines de animação sem acoplamento extra em `Update`.

## Explorar o código

O repositório contém o projeto Unity completo (cenas, prefabs, sprites, animações, áudio e scripts C#), pronto para abrir e compilar localmente:

1. Instale o **Unity `6000.7.0f1`** pelo Unity Hub.
2. Clone este repositório e abra a pasta raiz no Unity Hub.
3. Abra a cena `Assets/Scenes/Start.unity` (primeira cena da ordem de build: `Start` -> `Game` -> `FinalScene`) e pressione **Play**.

Passo a passo completo (instalação da Unity, primeira importação, controles, build e problemas comuns): [`docs/como-testar.md`](docs/como-testar.md).

Os scripts principais vivem em `Assets/Scripts/`, organizados sob o namespace `TheyCantSeeUs` com o arquivo de montagem `TheyCantSeeUs.asmdef`.

## Créditos

- **BG Studios** — criado originalmente para a **Abyssal's Pixel Game Jam #7**
  - **Bernardo Perona** — Programação e Level Design
  - **Guilherme Souza** — Arte e Som
- **Áudios de terceiros** — cada arquivo mantém a licença original indicada abaixo:

| Arquivo | Obra e autor | Licença |
| --- | --- | --- |
| `Assets/Audio/Music/(maintheme)Ashbrg - Spy.mp3` | *Spy* — **Ashbrg** (álbum *Music for Cats*), [Free Music Archive](https://freemusicarchive.org/music/Ashbrg/Music_for_Cats_1467/Spy/) | [CC BY-NC-ND 3.0](https://creativecommons.org/licenses/by-nc-nd/3.0/) |
| `Assets/Audio/Music/(ending)GeeNerve - Carry Me Again.mp3` | *Carry Me Again* — **GeeNerve** (álbum *Suspense Dance Delights*), [Free Music Archive](https://freemusicarchive.org/music/GeeNerve/Suspense_Dance_Delights/07_Carry_Me_Again_64kb/) | [CC BY-NC-SA 3.0 US](https://creativecommons.org/licenses/by-nc-sa/3.0/us/) |
| `Assets/Audio/ButtonClick/413690__splatfreesound__click.mp3` | *Click* — **SplatFreeSound**, [Freesound](https://freesound.org/people/splatfreesound/sounds/413690/) | [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/) |
| `Assets/Audio/Sound Effects/formiga_mastigando.wav` | *Crunch* — **Mattias "MATTIX" Lahoud** (conta *LilMati*), [Freesound](https://freesound.org/people/LilMati/sounds/348112/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/Audio/Sound Effects/empurrando_objeto.wav` | *Soft Stuff* — **Mattias "MATTIX" Lahoud** (conta *LilMati*), [Freesound](https://freesound.org/people/LilMati/sounds/516329/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/Audio/Sound Effects/formiga_andando.wav` | *Bug's steps* — **Hawkeye_Sprout**, [Freesound](https://freesound.org/people/Hawkeye_Sprout/sounds/469042/) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| `Assets/Audio/Sound Effects/pisado_inseto.wav` | *20110629.crush.02* — **dobroide**, [Freesound](https://freesound.org/people/dobroide/sounds/123503/) | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) |
| `Assets/Audio/Sound Effects/hard_Stomp.wav` | *Hard Stomp Sound* — **phiIRaco**, [Freesound](https://freesound.org/people/phiIRaco/sounds/512483/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/Audio/Sound Effects/people_Talking.mp3` | *People_Talking_Event_2* — **SMKoski02**, [Freesound](https://freesound.org/people/SMKoski02/sounds/876329/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/Audio/Sound Effects/pisada_leve.mp3` | *Stomp studio bang* — **MyInnerWill**, [Freesound](https://freesound.org/people/MyInnerWill/sounds/709243/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `Assets/AudioStartScreen/8 bit Chase.wav` | *Chase 8-Bit* — **Volvion**, [Freesound](https://freesound.org/people/Volvion/sounds/315717/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |

## Licença

Este projeto é distribuído sob a licença **Creative Commons Attribution-NonCommercial-ShareAlike 4.0 International (CC BY-NC-SA 4.0)** — consulte o arquivo [LICENSE](LICENSE) para detalhes. Os áudios de terceiros listados em [Créditos](#créditos) **não** estão sob essa licença: cada um mantém os termos da licença original do seu autor.

---

<div align="center">

Feito pela **BG Studios** para a Abyssal's Pixel Game Jam #7 e atualizado para Unity 6.7.

</div>
