# Biblioteca de Fontes de Estudo

Curadoria de documentação oficial, artigos, vídeos, papers e cursos gratuitos para a trilha autodidata de **Engenharia de IA Aplicada (LLMs e RAG) em C# / .NET**, organizada por módulo, semana e tópico.

> As fontes originais vêm do portal da trilha (`portal-trilha/index.html`). Itens marcados com **(Complementar)** foram adicionados para reforçar tópicos específicos, especialmente no ecossistema **.NET** e na **Gemini API**.

## Legenda de Status

- `⬜` A estudar
- `🔄` Em andamento
- `✅` Concluído

---

## Módulo 1 — Fundamentos de LLMs e Engenharia de Prompt

### Semana 1 — Setup .NET, Consumo de API e Prompts

#### Fundamentos de LLMs (visão de engenharia)
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Intro to Large Language Models (1h)](https://www.youtube.com/watch?v=zjkBMFhNj_g) — Andrej Karpathy · YouTube | Vídeo | Explicação visual de como um LLM funciona por baixo dos panos. | ⬜ |

#### Engenharia de Prompt
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [ChatGPT Prompt Engineering for Developers](https://learn.deeplearning.ai/) — DeepLearning.AI | Curso | Curto (~1h30), prático e direto ao ponto sobre refinamento iterativo via código. | ⬜ |
| [Prompt Engineering Overview & Tool Use](https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/overview) — Anthropic Docs | Docs | Guia didático para estruturar *System Prompts*, tags XML e chamadas de função. | ⬜ |
| [Prompt Engineering Guide](https://www.promptingguide.ai/) — promptingguide.ai | Artigo | Consulta rápida para padrões como *Few-Shot* e *Chain-of-Thought*. | ⬜ |

#### Consumo de API e Streaming
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Gemini API Docs](https://ai.google.dev/gemini-api/docs) — Google AI for Developers | Docs | Referência oficial para streaming, janelas longas e *Function Calling* com camada gratuita. | ⬜ |

---

### Semana 2 — Structured Outputs, Resiliência e Abstrações

#### Structured Outputs e Function Calling
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Structured Outputs Guide](https://platform.openai.com/docs/guides/structured-outputs) — OpenAI Platform Docs | Docs | Como forçar respostas em JSON Schema estrito sem depender de regex. | ⬜ |
| [Gemini API — Structured Outputs](https://ai.google.dev/gemini-api/docs/structured-output) *(Complementar)* — Google AI for Developers | Docs | Uso de JSON Schema estrito diretamente na Gemini API. | ⬜ |
| [Gemini API — Function Calling](https://ai.google.dev/gemini-api/docs/function-calling) *(Complementar)* — Google AI for Developers | Docs | Como conectar o modelo a funções e ferramentas externas. | ⬜ |

#### Conceitos Consolidados e Ecossistema .NET
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Generative AI for Beginners (Aulas 1–6)](https://github.com/microsoft/generative-ai-for-beginners) — Microsoft · GitHub | Curso | Consolidar conceitos de tokens, temperatura, prompts e consumo de APIs. | ⬜ |
| [Microsoft.Extensions.AI Overview](https://learn.microsoft.com/en-us/dotnet/ai/ai-extensions) — Microsoft Learn | Docs | Abstração oficial do ecossistema .NET para provedores de IA. | ⬜ |

#### Resiliência e Controle de Falhas
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Build resilient HTTP apps in .NET](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience) *(Complementar)* — Microsoft Learn | Docs | Políticas de *retry* com *exponential backoff* para HTTP 429 / 503 usando `Microsoft.Extensions.Http.Resilience`. | ⬜ |

---

## Módulo 2 — Embeddings e Bancos de Dados Vetoriais

### Semana 3 — Extração, Chunking e Banco Vetorial

#### Extração e Limpeza de Documentos
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Preprocessing Unstructured Data for LLM Apps](https://www.deeplearning.ai/short-courses/preprocessing-unstructured-data-for-llm-applications/) — DeepLearning.AI | Curso | Focado em extrair texto limpo de PDFs, tabelas e HTML antes de vetorizar. | ⬜ |
| [UglyToad.PdfPig](https://github.com/UglyToad/PdfPig) *(Complementar)* — GitHub | Docs | Biblioteca .NET open-source para leitura e extração de texto de PDFs. | ⬜ |

#### Estratégias de Chunking
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Chunking Strategies for LLM Applications](https://www.pinecone.io/learn/chunking-strategies/) — Pinecone Learn | Artigo | Comparação clássica entre *chunking* fixo, recursivo e semântico + papel do *overlap*. | ⬜ |

#### Bancos de Dados Vetoriais
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [pgvector (GitHub Oficial)](https://github.com/pgvector/pgvector) — pgvector | Docs | Como adicionar busca vetorial direto no PostgreSQL com filtros relacionais. | ⬜ |
| [Qdrant Concepts & Filtering](https://qdrant.tech/documentation/concepts/filtering/) — Qdrant Docs | Docs | Explicação visual sobre HNSW e combinação de vetores com *payload filtering*. | ⬜ |

---

### Semana 4 — Embeddings, Idempotência e Filtros

#### Embeddings e Busca Semântica
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Vector Databases: from Embeddings to Applications](https://learn.deeplearning.ai/courses/vector-databases-embeddings-applications/) — DeepLearning.AI | Curso | Como vetores representam significado, busca aproximada (ANN) e consultas. | ⬜ |
| [Embedding Wikipedia Articles for Search](https://cookbook.openai.com/examples/embedding_wikipedia_articles_for_search) — OpenAI Cookbook | Artigo | Fluxo completo de vetorização e busca semântica em código limpo. | ⬜ |
| [Gemini API — Embeddings](https://ai.google.dev/gemini-api/docs/embeddings) *(Complementar)* — Google AI for Developers | Docs | Geração de embeddings e dimensões vetoriais usando a Gemini API. | ⬜ |

#### Experimentos Locais
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [ChromaDB Getting Started](https://docs.trychroma.com/docs/overview/getting-started) — Chroma Docs | Docs | Alternativa leve para experimentos locais rápidos em memória. | ⬜ |

---

## Módulo 3 — Arquitetura RAG na Prática

### Semana 5 — Primeiro RAG em C# Puro

#### Fundamentos e Arquitetura de RAG
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [LlamaIndex — High-Level Concepts & RAG](https://docs.llamaindex.ai/en/stable/getting_started/concepts/) — LlamaIndex Docs | Docs | Visualização clara da separação entre ingestão, indexação e consulta. | ⬜ |
| [Build a RAG App](https://python.langchain.com/docs/tutorials/rag/) — LangChain Docs | Docs | Referência do ecossistema para comparar após construir em C# puro. | ⬜ |
| [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks](https://arxiv.org/abs/2005.11401) *(Complementar)* — Lewis et al. (arXiv) | Paper | Artigo original que introduziu o conceito de RAG. | ⬜ |
| [Build a RAG application with .NET](https://learn.microsoft.com/en-us/dotnet/ai/quickstarts/build-rag-application) *(Complementar)* — Microsoft Learn | Docs | Guia oficial de referência para RAG no ecossistema .NET. | ⬜ |

---

### Semana 6 — Memória de Conversa e Semantic Kernel

#### Orquestração em .NET
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Semantic Kernel Documentation](https://learn.microsoft.com/en-us/semantic-kernel/overview/) — Microsoft Learn | Docs | Orquestração oficial recomendada para C# / .NET. | ⬜ |
| [Semantic Kernel — Chat Completion](https://learn.microsoft.com/en-us/semantic-kernel/concepts/ai-services/chat-completion/) *(Complementar)* — Microsoft Learn | Docs | Como gerenciar `ChatHistory` e múltiplos turnos em C#. | ⬜ |
| [Semantic Kernel (GitHub)](https://github.com/microsoft/semantic-kernel) *(Complementar)* — Microsoft | Docs | Código-fonte e exemplos oficiais em C#. | ⬜ |

#### Histórico de Conversa e Query Rewriting
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [LangChain: Chat with Your Data](https://www.deeplearning.ai/short-courses/langchain-chat-with-your-data/) — DeepLearning.AI | Curso | Padrões práticos para histórico de conversa e reescrita de perguntas. | ⬜ |

---

### Semana 7 — Busca Híbrida e Reranking

#### Busca Híbrida (BM25 / Full-Text + Vetorial)
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Contextual Retrieval](https://www.anthropic.com/news/contextual-retrieval) — Anthropic Engineering | Artigo | Como busca híbrida + *reranking* derrubam drasticamente falhas de RAG. | ⬜ |
| [PostgreSQL Full Text Search](https://www.postgresql.org/docs/current/textsearch.html) *(Complementar)* — PostgreSQL Docs | Docs | Base para combinar busca lexical com `pgvector`. | ⬜ |
| [Qdrant Hybrid Queries](https://qdrant.tech/documentation/concepts/hybrid-queries/) *(Complementar)* — Qdrant Docs | Docs | Como combinar vetores densos e esparsos em uma mesma consulta. | ⬜ |

#### Reranking e RAG Avançado
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Rerank Overview](https://docs.cohere.com/docs/rerank-overview) — Cohere Docs | Docs | Por que um *Cross-Encoder* melhora tanto a precisão dos trechos enviados ao LLM. | ⬜ |
| [Building and Evaluating Advanced RAG Apps](https://www.deeplearning.ai/short-courses/building-evaluating-advanced-rag/) — DeepLearning.AI | Curso | Técnicas avançadas de recuperação e ajustes finos de contexto. | ⬜ |

---

## Módulo 4 — Avaliação, Observabilidade e Produção

### Semana 8 — Golden Dataset e Evals Automatizados

#### Golden Datasets e Métricas de RAG
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Your AI Product Needs Evals](https://hamel.dev/blog/posts/evals/) — Hamel Husain | Artigo | Guia prático para criar *Golden Datasets* confiáveis e sair do "olhômetro". | ⬜ |
| [Ragas — Available Metrics](https://docs.ragas.io/en/stable/concepts/metrics/available_metrics/) — Ragas Docs | Docs | Referência para *Context Precision/Recall*, *Faithfulness* e *Answer Relevancy*. | ⬜ |

#### Avaliação Automatizada (LLM-as-a-Judge)
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Evaluating and Debugging Generative AI](https://www.deeplearning.ai/short-courses/evaluating-debugging-generative-ai/) — DeepLearning.AI | Curso | Como comparar versões de prompts e modelos de forma objetiva. | ⬜ |

---

### Semana 9 — Observabilidade, Guardrails e Produção

#### Observabilidade e Tracing
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [Langfuse Docs — Tracing & Prompts](https://langfuse.com/docs) — Langfuse | Docs | Observabilidade open-source para latência, custos e inspeção de *chunks*. | ⬜ |
| [Observability with OpenTelemetry in .NET](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/observability-with-otel) *(Complementar)* — Microsoft Learn | Docs | Fundamentos de traces e métricas nativas em .NET. | ⬜ |
| [.NET Aspire Dashboard](https://learn.microsoft.com/en-us/dotnet/aspire/fundamentals/dashboard/overview) *(Complementar)* — Microsoft Learn | Docs | Visualização local de traces OpenTelemetry para depuração. | ⬜ |

#### Segurança e Guardrails
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [OWASP Top 10 for LLM Applications](https://genai.owasp.org/llm-top-10/) — OWASP | Docs | Leitura essencial sobre *Prompt Injection* e vazamento de dados sensíveis (PII). | ⬜ |
| [Quality and Safety for LLM Applications](https://www.deeplearning.ai/short-courses/quality-and-safety-for-llm-applications/) — DeepLearning.AI | Curso | Detecção de alucinações, desvios de resposta e *guardrails* básicos. | ⬜ |

#### Lições de Produção
| Fonte | Tipo | Descrição | Status |
| :--- | :--- | :--- | :---: |
| [What We Learned from a Year of Building with LLMs](https://applied-llms.org/) — O'Reilly · Eugene Yan et al. | Artigo | Custos, latência, avaliação e armadilhas reais em produção. | ⬜ |
