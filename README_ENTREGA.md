# README_ENTREGA - Projeto Final de Game Development (Unity 2D)

## 1. Identificacao do Projeto

- Curso: Analise e Desenvolvimento de Sistemas
- Disciplina/Projeto: Game Development
- Tipo: Jogo de Plataforma 2D Original
- Engine: Unity (C#)

Este repositorio contem a implementacao do projeto com a estrutura de pastas solicitada e scripts organizados por contexto em `Assets/_Project/`.

## 2. Observacao Importante de Execucao

Este projeto foi desenvolvido para Unity e **nao e um site/webapp**.
A execucao completa do jogo requer Unity Editor instalado na maquina avaliadora.

Nesta maquina de desenvolvimento houve restricao de instalacao de software, portanto nao foi possivel executar playtest local no editor.

Mesmo assim, os scripts e a arquitetura foram implementados para permitir execucao imediata no Unity:

- Bootstrap automatico de jogo e HUD
- Geracao automatica de fase para teste rapido
- Progressao de fases com dificuldade incremental

## 3. Requisitos Atendidos (Skill)

### 3.1 Mecânicas do Jogador

Implementado em:

- `Assets/_Project/Scripts/Player/PlayerInput.cs`
- `Assets/_Project/Scripts/Player/PlayerController.cs`
- `Assets/_Project/Scripts/Player/PlayerHealth.cs`

Mecanicas presentes:

- Andar
- Correr
- Pular
- Escalar (com gravidade zerada durante escalada e restauracao ao sair)

Uso de fisica:

- `Rigidbody2D`
- `Collider2D` (Capsule/Box conforme prefab/cena)

### 3.2 Animacoes e Animator

Integracao feita por parametros no `PlayerController`:

- `speed` (float)
- `isGrounded` (bool)
- `isClimbing` (bool)

### 3.3 Design de Niveis e Progressao

Implementado em:

- `Assets/_Project/Scripts/Core/SceneController.cs`
- `Assets/_Project/Scripts/Core/AutoLevelSpawner.cs`
- `Assets/_Project/Scripts/Enemy/EnemyPatrol.cs`
- `Assets/_Project/Scripts/Core/DamageZone.cs`
- `Assets/_Project/Scripts/Core/CollectibleItem.cs`
- `Assets/_Project/Scripts/Core/LevelGoal.cs`

Cobertura:

- Fluxo de 3 a 5 fases (cenas reais ou modo virtual de fases)
- Dificuldade incremental por fase
- Obstaculos (dano/queda)
- Coletaveis
- Inimigos com patrulha basica

### 3.4 HUD, UI e Feedback

Implementado em:

- `Assets/_Project/Scripts/UI/HUDController.cs`
- `Assets/_Project/Scripts/UI/UIManager.cs`
- `Assets/_Project/Scripts/Core/RuntimeBootstrap.cs`
- `Assets/_Project/Scripts/Core/GameManager.cs`

HUD exibe:

- Pontuacao
- Vidas
- Itens coletados
- Nivel atual

Feedback imediato:

- Pulso visual no pulo
- Flash visual no dano
- Pulso visual na coleta

### 3.5 Arquitetura de Audio

Implementado em:

- `Assets/_Project/Scripts/Core/SoundManager.cs`

Cobertura:

- `AudioSource.PlayOneShot()` para SFX (pulo, dano, coleta)
- BGM em loop com gerenciamento centralizado

## 4. Estrutura de Pastas

A organizacao solicitada foi mantida em `Assets/_Project/`:

- `Animations/`
- `Audio/Music/`
- `Audio/SFX/`
- `Prefabs/`
- `Scenes/`
- `Scripts/Core/`
- `Scripts/Enemy/`
- `Scripts/Player/`
- `Scripts/UI/`
- `Sprites/Environment/`
- `Sprites/Items/`
- `Sprites/UI/`

## 5. Scripts Principais para Avaliacao Rapida

- Bootstrap/entrada: `Assets/_Project/Scripts/Core/RuntimeBootstrap.cs`
- Geracao de fase: `Assets/_Project/Scripts/Core/AutoLevelSpawner.cs`
- Controle do jogador: `Assets/_Project/Scripts/Player/PlayerController.cs`
- Estado global: `Assets/_Project/Scripts/Core/GameManager.cs`
- Controle de fases: `Assets/_Project/Scripts/Core/SceneController.cs`
- HUD: `Assets/_Project/Scripts/UI/HUDController.cs`
- Audio: `Assets/_Project/Scripts/Core/SoundManager.cs`


## 6. Conclusao

O projeto foi estruturado e implementado conforme os requisitos tecnicos da skill, com foco em arquitetura organizada, mecanicas obrigatorias, progressao de fases, HUD funcional e sistema de audio. O pacote esta preparado para avaliacao no Unity Editor.
