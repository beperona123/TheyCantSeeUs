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
