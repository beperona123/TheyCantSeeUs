# Sistemas e entidades

Comportamento dos sistemas de gameplay e catálogo dos prefabs. Para cenas e convenções, veja [`arquitetura.md`](arquitetura.md).

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="media/systems-pt-dark.svg">
  <img src="media/systems-pt-light.svg" alt="Entrada, obstáculos e sapatos alimentam a colônia, que verifica a força dos objetos empurráveis e aciona fades e cenas" width="100%">
</picture>

</div>

## Colônia de formigas

Implementada em `Ant` (formiga líder) e `AntFollower` (seguidoras).

| Aspecto | Comportamento |
| --- | --- |
| Movimento | `WASD`/setas via `Input.GetAxis`; `FixedUpdate` aplica `MovePosition` com `maxSpeed` (frente) ou `backSpeed` (ré) |
| Mira | A formiga gira com `Slerp` em direção ao mouse, a `rotationSpeed` configurável |
| Recrutamento | Tocar um objeto com a tag `AntToJoin` inicia o fade; no pico do fade, `AddAnt` instancia uma seguidora atrás da fila (espaçamento de `-0.4` em Y), desativa o item recrutado e aumenta a massa (`3` por formiga) |
| Colisor | O `BoxCollider2D` da líder cresce na vertical para cobrir a fila inteira |
| Animação | `AntFollower` copia o estado do `Animator` da líder (andar, parado, empurrando) |
| Perda | `LoseAnt` reduz a contagem; se sobrar alguma, o fade remove a última seguidora (animação `death`) e devolve o item recrutado ao mapa; se zerar, a cena atual recarrega após `timeToRestart` |

## Pisadas: sapatos e pedestres

<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="media/stomp-cycle-pt-dark.svg">
  <img src="media/stomp-cycle-pt-light.svg" alt="Ciclo de uma pisada: sapato invisível, sombra se forma, sapato desce, pisada com dano, sapato sobe e sombra se desfaz" width="100%">
</picture>

</div>

O dano só acontece no estado de pisada: o colisor do sapato fica ligado, e um contato com a tag `Player` chama `Ant.LoseAnt`.

| Script | Papel |
| --- | --- |
| `Shoe` | Sapato que patrulha. Máquina de estados em `FixedUpdate` (`Waiting`, `ShadowForming`, `Lowering`, `Stomping`, `Raising`, `ShadowUnforming`); vira 180° depois de `stepsToTurn` ciclos |
| `WalkingShoe` | Sapato de pedestre. Estados dirigidos por corrotinas (inclui `OnTheGround`); some depois de `maxStepsToDestroy` passos |
| `WalkingPerson` | Coordena dois `WalkingShoe` em passos alternados; o primeiro passo usa o dobro da velocidade de perna |
| `WalkingPersonSpawner` | Instancia um pedestre novo sempre que o anterior termina; o atraso é fixo ou sorteado entre `0,5×` e `2×` de `delay` |

## Objetos empurráveis

`Pushable` mantém o `Rigidbody2D` como `Kinematic` (com `useFullKinematicContacts`, para os contatos continuarem chegando). Ao encostar, `Ant.TryPushing` pergunta `CanAntsPush(antCount)`:

- **Formigas suficientes** (`antsToPush`): o corpo vira `Dynamic` e a colônia empurra.
- **Insuficientes:** o objeto é parado e travado de novo, e a entrada do jogador fica bloqueada por `timeToRestart` segundos.

Ao soltar o contato, `StopPushing` zera a velocidade e trava o corpo.

## Efeitos de cenário

| Elemento (tag) | Efeito |
| --- | --- |
| Obstáculo (`Obstacle`) | Divide as velocidades por `speedChangeFactor` (padrão `1,5`) ao entrar e restaura ao sair |
| Açúcar (`PowerUp`) | O item é destruído e as velocidades são multiplicadas por `speedChangeFactor` durante `powerUpDuration` segundos |

## Fades, interface e áudio

| Script | Função |
| --- | --- |
| `FadeController` | Fade de tela cheia usado para recrutar ou perder uma formiga; troca a fila no pico do fade |
| `CanvasControl` | Esmaece o overlay inicial depois de um atraso |
| `FadeInLogo` | Pulsa a transparência da imagem do prompt de início |
| `FirstTrack` | Sobe o volume da trilha da abertura ao iniciar e o abaixa ao pressionar `Enter` |
| `SceneController` | Libera `Enter` após a abertura, escurece a tela e carrega `Game` |
| `Ant` / `Shoe` / `WalkingShoe` | Áudio de caminhada em loop (formiga) e som de pisada (sapatos) via `AudioSource` |

## Catálogo de prefabs

| Categoria | Prefabs |
| --- | --- |
| Formigas e cenário | `Master Ant`, `Follower Ant`, `Ant to Join`, `Sugar`, `Wall Crack` |
| Obstáculos (`PreFabs/Obstacles/`) | `Blue Pen Cap`, `Red Pen Cap`, `Bullet Shell`, `Hair Ball`, `Hair Clip`, `Medicine`, `Paper Clip` |
| Empurráveis (`PreFabs/Pushables/`) | `Eraser`, `Paper Ball`, `Pencil` |
| Sapatos (`PreFabs/Hazards/`) | `Shoe` |
| Sapatos de pedestre (`Hazards/Shoes/`) | `Walking High Heel`, `Walking Shoe`, `Walking Sneakers` |
| Pedestres (`Hazards/Walkers/`) | `Small High Heel Slow Walker`, `Small Sneakers Slow Walker`, `Small Social Shoe Slow Walker`, `Small Social Shoe Fast Walker`, `Medium Social Shoe Fast Walker`; gerados por `Person Spawner` |
