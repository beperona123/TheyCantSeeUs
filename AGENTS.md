# AGENTS.md
# Toda mudança de planejamento (aqui ou no planejamento geral) deve atualizar a issue de planejamento (mãe) e suas subissues no GitHub Issues.

## Planejamento e fluxo de trabalho
- A issue mãe `Planejamento Go Public` e suas subissues no GitHub Issues são a fonte única de verdade de escopo, critérios de aceite, estimativas e prazos (data limite geral: `04/01/2027`).
- Toda alteração de planejamento (neste repositório ou no planejamento geral do portfólio) deve atualizar a issue mãe e as subissues afetadas antes de encerrar a tarefa.
- Trabalhe com no máximo **1 branch e 1 PR por subissue**, vinculando o PR à subissue correspondente.
- Mantenha o repositório **privado** até confirmação explícita do usuário para torná-lo público.

## Convenções Unity e Git
- Preserve os arquivos `.meta` ao mover, renomear ou remover itens em `Assets/` (preferencialmente via Unity Editor `6000.7.0f1`).
- Valide mudanças que alterem referências de componentes em cenas (`.unity`) ou prefabs (`.prefab`) no Unity Editor `6000.7.0f1`.

## Documentação Viva (PT-BR)

Toda documentação técnica deste repositório segue PT-BR (exceto `README.en.md` e `LICENSE`).

| Área alterada no código | Documentação a atualizar |
|---|---|
| `Assets/Scenes/`, `GameConstants.cs`, `SceneController`, `FinalLevelTrigger`, `BackToStart`, `ProjectSettings/` | [`docs/arquitetura.md`](docs/arquitetura.md) |
| `Ant*.cs`, `Shoe*.cs`, `Walking*.cs`, `Pushable.cs`, `Fade*.cs`, `PreFabs/` | [`docs/sistemas.md`](docs/sistemas.md) |
| Mecânica, controles ou créditos de áudio | `README.md` e `README.en.md` (manter PT/EN em sincronia) |
| Versão da Unity, pacotes, cenas do build ou controles | [`docs/como-testar.md`](docs/como-testar.md) |

- **Ao entregar feature ou mudança arquitetural:** atualize no mesmo PR os documentos mapeados acima.
- **Manutenção contínua:** se notar divergência entre documentação e código, corrija o documento junto.
- **Sem excesso de arquivos:** agrupe por domínio em `docs/`; não crie um `.md` por entidade.
- **Diagramas:** sempre em pixel art animada na identidade do projeto (SVG em `docs/media/`, variantes `-light` e `-dark`, grade de pixels única, paleta azul/vermelho do game loop, sprites reais de `Assets/Sprites/`). Não use Mermaid nem diagramas com aparência genérica.
- **Créditos de terceiros:** todo áudio ou arte que não seja da BG Studios deve constar na tabela de créditos dos dois READMEs com autor, licença e fonte.
