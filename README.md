# Debug Dash

Jogo de plataforma 2D feito na **Unity** com **C#**, desenvolvido como projeto final da disciplina de **Game Development** (curso de Análise e Desenvolvimento de Sistemas, UniFECAF).

![Fase 1](docs/prints/fase_1.png)

## História

O data center inteiro caiu! O robô técnico **BIT** foi chamado para consertar **3 salas** de servidores. Em cada sala, é preciso encontrar o **PATCH** (o disquete verde, uma correção de software) e levá-lo até a **porta de saída**. No caminho, bugs patrulham o chão, espinhos (falhas de hardware) ameaçam o robô e chips de memória dão pontos extras para quem explorar.

## Como baixar e jogar (Windows)

1. Baixe o jogo na aba **Releases** deste repositório: **[Baixar Debug Dash (Windows)](COLE_AQUI_O_LINK_DO_RELEASE)**
2. Extraia o arquivo `.zip`.
3. Abra o arquivo **DebugDash.exe** (se o Windows avisar sobre "aplicativo desconhecido", clique em *Mais informações* e depois em *Executar assim mesmo*).
4. Na tela inicial, aperte **ENTER** para jogar.

## Controles

| Ação | Tecla |
| --- | --- |
| Andar | `A` / `D` ou setas esquerda/direita |
| Correr | `Shift` (segurar) |
| Pular | `Espaço` (segure mais tempo para pular mais alto) |
| Subir / descer escadas | `W` / `S` ou setas cima/baixo |
| Pausar | `Esc` ou `P` |
| Reiniciar a fase | `R` |
| Confirmar (menus) | `Enter` |

## Mecânicas

- **Movimento:** andar, correr, pular (com *coyote time*, *jump buffering* e altura variável) e escalar escadas.
- **Objetivo:** pegar o PATCH para destrancar a porta de cada fase.
- **Coletáveis:** chips de memória (+100 pontos cada). Pegar todos os chips de uma fase dá bônus de +1000.
- **Inimigos:** os bugs patrulham o chão. Pule em cima deles para derrotá-los (+200 pontos); encostar de lado tira uma vida.
- **Perigos:** espinhos e buracos no chão. Você começa com **3 vidas**; ao chegar a zero, é game over.
- **HUD:** vidas, chips coletados, ícone do PATCH, pontuação e nome da fase.

## Fases

| Fase | Nome | Destaques |
| --- | --- | --- |
| 1 | Sala de Servidores | Tutorial: buracos curtos, uma escada, 1 inimigo, 14 chips |
| 2 | Corredor de Cabos | Buraco de 4 blocos (exige correr), 2 escadas, 3 inimigos, 13 chips |
| 3 | Núcleo do Data Center | Fase mais longa, escadaria, escada alta, 3 inimigos, 6 espinhos, 16 chips |

| Fase 2 | Fase 3 | Vitória |
| --- | --- | --- |
| ![Fase 2](docs/prints/fase_2.png) | ![Fase 3](docs/prints/fase_3.png) | ![Vitória](docs/prints/vitoria.png) |

Mapas completos das fases: [Fase 1](docs/prints/mapa_fase1.png), [Fase 2](docs/prints/mapa_fase2.png), [Fase 3](docs/prints/mapa_fase3.png).

Tela inicial:

![Menu](docs/prints/menu.png)

## Como abrir o projeto na Unity

1. Instale o **Unity Hub** e a versão **Unity 6000.7.0f1 (6.7 LTS)**.
2. No Hub, clique em **Add > Add project from disk** e escolha a pasta deste repositório.
3. Abra a cena `Assets/DebugDash/Scenes/Menu.unity` e clique em **Play**.
4. (Opcional) O menu **Debug Dash > 1 - Construir Jogo** recria as cenas e animações automaticamente.

## Estrutura do projeto

```text
Assets/DebugDash/
  Scripts/                 código C# do jogo
    PlayerController.cs    movimento, pulo, escada, dano
    EnemyPatrol.cs         inimigo patrulheiro
    GameManager.cs         regras, estados, pontos, vidas e áudio
    Hud.cs                 interface (vidas, chips, pontos)
    LevelBuilder.cs        monta a fase a partir do mapa em texto
    LevelData.cs           mapas das 3 fases
    (outros: Pickup, Hazard, ExitDoor, Ladder, Solid, CameraFollow, MenuController, etc.)
  Editor/                  ferramenta que monta cenas e animações
  Resources/Sprites/       sprites em pixel art
  Resources/Audio/         efeitos sonoros e trilha
  Resources/Animations/    clipes e Animator Controllers
  Scenes/                  Menu, Level1, Level2, Level3
docs/                      relatório teórico (PDF) e prints
```

## Tecnologias

- Unity 6000.7.0f1 LTS (2D)
- C#
- Animator e AnimationClips da Unity
- UGUI (interface) e AudioSource (áudio)

## Créditos

- **Autor:** Gabriel Silva de Medeiros
- **Sprites:** pixel art original, criada para este projeto (gerada por script em Python com a biblioteca Pillow). Nenhum asset de terceiros.
- **Áudio:** efeitos e trilha originais, sintetizados por script (Python com NumPy). Nenhum áudio de terceiros.
- **Apoio de IA:** o projeto contou com o apoio do assistente de IA Claude (Anthropic) na geração de código, sprites e sons procedurais e na documentação.

## Documentação

O relatório teórico completo está em [`docs/Relatorio_Teorico_Debug_Dash.pdf`](docs/Relatorio_Teorico_Debug_Dash.pdf).
