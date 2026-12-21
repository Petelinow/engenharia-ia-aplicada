# Engenharia de IA Aplicada (LLMs e RAG) em .NET

Este repositório registra a minha jornada autodidata para aprender **Engenharia de IA Aplicada** — do consumo direto de LLMs até arquiteturas RAG, avaliação automatizada e observabilidade em produção — utilizando **C# / .NET**.

## Objetivo

Construir autonomia técnica real em IA aplicada sem depender apenas de tutoriais soltos ou soluções prontas. A ideia central é tratar o aprendizado como um projeto de engenharia contínuo: entender os fundamentos antes das abstrações, tomar decisões conscientes de arquitetura e custo, e registrar a evolução ao longo do tempo.

## Método de Estudo com IA

Em vez de usar IA apenas para gerar código, ela faz parte do próprio processo de formação em duas frentes:

1. **Planejamento da Trilha:** utilizei o próprio **Gemini** como assistente para estruturar a **Trilha de RAG e LLM**, organizando os temas em um plano progressivo e prático de **9 semanas**.
2. **Code Review Crítico Semanal:** ao final de cada ciclo, utilizo uma skill dedicada (`ai-rag-code-reviewer`) em uma conversa separada da implementação. Ela atua como um *Tech Lead* rigoroso, avaliando segurança, custos/tokens, resiliência, performance, arquitetura e qualidade de RAG — gerando perguntas estratégicas para reflexão e registrando o histórico em [`docs/reviews/`](docs/reviews/README.md).

## Visão Geral do Plano de 9 Semanas

| Módulo | Semanas | Foco Conceitual |
| :--- | :--- | :--- |
| **1 — Fundamentos de LLMs e Engenharia de Prompt** | 1–2 | Consumo de APIs de LLM em .NET, prompts versionados, streaming, *Structured Outputs*, resiliência e controle de tokens |
| **2 — Embeddings e Bancos de Dados Vetoriais** | 3–4 | Extração e limpeza de dados, *chunking*, embeddings, bancos vetoriais, idempotência e filtros por metadado |
| **3 — Arquitetura RAG na Prática** | 5–7 | Construção de RAG em C# puro, aterramento (*grounding*) com citações, memória de conversa, abstrações (Semantic Kernel), busca híbrida e *reranking* |
| **4 — Avaliação, Observabilidade e Produção** | 8–9 | *Golden Dataset*, avaliação automatizada (*LLM-as-a-Judge*), *tracing*, *guardrails* de segurança/PII e análise comparativa de melhorias |

## Princípios de Aprendizado

- **Prática real antes da abstração:** entender o que acontece por baixo dos panos (HTTP, payloads, prompts, tokens, busca vetorial) antes de adotar frameworks.
- **Segurança por padrão:** chaves de API e dados sensíveis nunca entram no controle de versão; configurações locais ficam em *User Secrets* ou variáveis de ambiente.
- **Medição acima de achismo:** decisões sobre prompts, *chunking* e busca devem ser validadas com testes e critérios objetivos, não apenas no "olhômetro".
- **Sem atalhos:** a revisão técnica prioriza apontar riscos e provocar reflexão, mantendo a responsabilidade das decisões e da implementação comigo.

## Estrutura do Repositório

```text
Engenharia_IA_Aplicada/
├── .agents/skills/ai-rag-code-reviewer/  # Critérios e fluxo de revisão técnica semanal
├── docs/
│   ├── biblioteca-de-estudos.md          # Fontes de estudo organizadas por semana e tópico
│   └── reviews/                          # Histórico dos Code Reviews (semana-01 .. semana-09)
├── portal-trilha/index.html              # Portal local para acompanhar o plano de 9 semanas
└── src/                                  # Projetos práticos desenvolvidos ao longo da trilha
```

## Portal da Trilha e Biblioteca

- **Portal da trilha:** o plano completo, com referências e checklists por semana, pode ser acessado localmente abrindo [`portal-trilha/index.html`](portal-trilha/index.html) diretamente no navegador — sem necessidade de servidor ou dependências extras.
- **Biblioteca de estudos:** todas as fontes recomendadas (documentação oficial, artigos, vídeos, papers e cursos) estão catalogadas por módulo, semana e tópico em [`docs/biblioteca-de-estudos.md`](docs/biblioteca-de-estudos.md).
