# CPoty 🍯

> **Honeypot HTTP** — um servidor falso de painel administrativo criado para atrair, registrar e estudar tentativas de invasão.

O **CPoty** é um honeypot de baixa interação escrito em **C# / .NET 10**. Ele expõe uma tela de login falsa de um sistema de administração para capturar credenciais, requisições e o comportamento de atacantes automatizados (bots, scanners e força bruta) que encontram o serviço na internet. O servidor usa a biblioteca **HttpServerLite 2.1.5**.

> ⚠️ **Aviso:** use apenas em ambientes que você controla ou com autorização explícita. Não colete, armazene nem utilize dados de terceiros sem base legal. Este projeto tem finalidade educacional e de pesquisa em segurança.

---

## 🎯 Objetivo

- Simular um sistema administrativo realista para atrair atacantes.
- Registrar IPs, cabeçalhos HTTP, user-agents, credenciais enviadas e horários de acesso.
- Servir **HTTPS com certificado TLS**, tornando o serviço mais convincente e permitindo observar tentativas contra conexões cifradas.
- Gerar dados para estudo de padrões de ataque, detecção e resposta a incidentes.

---

## ✨ Funcionalidades

| Recurso | Status |
|---|---|
| Solution e projeto .NET 10 | ✅ Implementado |
| Dependência `HttpServerLite` 2.1.5 | ✅ Implementada |
| Servidor HTTP (`ServerHttps`) | 🚧 Em transição — ainda não compila |
| Rota padrão (`RoutaDefoult`) | 🚧 Esqueleto |
| Tela de login falsa (HTML) | 🚧 Base vazia |
| Estilo da tela (`style.css`) | 🚧 Arquivo vazio |
| Registro de acessos em `logs.txt` | ✅ Classe pronta (texto simples) |
| HTTPS nativo com certificado TLS | 🚧 Planejado |
| Captura de credenciais POST | 🚧 Planejado |
| Geoposicionamento / enriquecimento de logs | 🚧 Planejado |
| Painel para visualizar capturas | 🚧 Planejado |

> **Estado atual:** o projeto está em desenvolvimento e o build ainda falha porque as interfaces do servidor estão sendo migradas para o modelo do `HttpServerLite`. Veja [Como executar](#-como-executar).

---

## 🏗️ Estrutura do projeto

```
CPot/
├── CPot.slnx                  # Solution
├── Makefile                   # Atalhos de build/execução
├── README.md
├── Sobre.md
└── src/
    ├── src.csproj             # Projeto .NET 10
    ├── Program.cs             # Ponto de entrada
    ├── Infras/
    │   ├── Https/
    │   │   ├── ServerHttps.cs # Implementação do servidor
    │   │   └── RoutaDefoult.cs# Rota padrão
    │   ├── Logs/
    │   │   └── RegisterLogs.cs# Persistência dos logs em logs.txt
    │   └── Pages/
    │       ├── index.html     # Tela de login falsa
    │       └── style.css
    └── Interfaces/
        ├── Https/
        │   ├── IHttpsTemplate.cs
        │   └── IRotas.cs
        └── Logs/
            └── ILogsTemplate.cs
```

A arquitetura separa **infraestrutura** (`Infras`) das **abstrações** (`Interfaces`), facilitando trocar a implementação do servidor e do armazenamento de logs.

> A pasta `docs/` contém material de estudo local (guia do HttpServerLite e notas sobre `ctx`/`_`) e está no `.gitignore`: ela **não é versionada**.

---

## 🚀 Como executar

### Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Certificado TLS válido (apenas para o modo HTTPS, ainda planejado)

### Rodando

```bash
dotnet run --project src/src.csproj
```

Ou usando o `Makefile`:

```bash
make run
```

O servidor foi configurado para subir em `http://localhost:8090/` (`Program.cs`).

> ⚠️ **Build em transição:** hoje o projeto não compila
> (`Program.cs(9,61): error CS1525: Invalid expression term ')'`) porque a chamada de
> `CreateServer` e as interfaces ainda estão no esqueleto antigo. Os comandos acima
> passam a funcionar assim que essa migração for concluída.

Outros alvos do `Makefile`:

```bash
make build   # dotnet build CPot.slnx
make clean   # remove bin/ e obj/
```

---

## 🔐 HTTPS

O objetivo do projeto é operar como **honeypot HTTPS**. Para isso, o servidor deve:

1. Carregar um certificado PFX/PEM (nunca versionado — veja o `.gitignore`).
2. Configurar SSL no `HttpServerLite` (ou migrar para **Kestrel** com TLS).
3. Responder na porta `8443` (ou outra porta alta, se não houver privilégio de root).
4. Manter a tela de login idêntica à versão HTTP, para que o atacante não perceba a diferença.

Exemplo de configuração planejada:

```csharp
WebserverSettings settings = new WebserverSettings("0.0.0.0", 8443);
settings.Ssl = new WebserverSettings.SslSettings("honeypot.pfx", "senha");
```

> Em produção, prefira **Kestrel** por oferecer melhor suporte a TLS, HTTP/2 e certificados. O `HttpServerLite` é suficiente para um protótipo, mas está arquivado (sucessor: `Watson.Lite`).

---

## 📝 Logs

Os acessos são gravados em `logs.txt` no diretório de execução pela classe `RegisterLogs`. No momento o formato é **texto simples**; a evolução planejada é **JSON Lines** (um JSON por linha).

Formato planejado:

```json
{
  "timestamp": "2026-12-02T18:00:00Z",
  "ip": "203.0.113.10",
  "method": "POST",
  "path": "/login",
  "userAgent": "Mozilla/5.0 ...",
  "username": "admin",
  "password": "123456",
  "headers": {}
}
```

> `logs.txt`, certificados e demais artefatos de captura estão no `.gitignore` e **não devem ser commitados**.

---

## 🙈 O que não vai para o Git

O `.gitignore` foi configurado para manter o repositório limpo e seguro:

- **Build .NET:** `bin/`, `obj/`, `Debug/`, `Release/`, `*.dll`, `*.pdb`, `TestResults/` etc.
- **IDEs/editores:** `.vs/`, `.vscode/`, `.idea/`, arquivos temporários (`*.swp`, `*~`) e lixo de sistema (`.DS_Store`, `Thumbs.db`).
- **Documentação local:** a pasta `docs/`.
- **Dados do honeypot:** `logs.txt`, `logs/`, `captures/`, `*.pcap` e afins.
- **Segredos:** `*.pfx`, `*.key`, `*.pem`, `.env`, `secrets.json` e configurações locais.

---

## 🗺️ Roadmap

- [x] Criar solution, projeto .NET 10 e estrutura de pastas
- [x] Adicionar `HttpServerLite` 2.1.5
- [x] Implementar persistência básica de logs
- [ ] Corrigir o build e migrar as interfaces para o `HttpServerLite`
- [ ] Servir `index.html` e `style.css` reais
- [ ] Implementar HTTPS com certificado TLS
- [ ] Capturar e registrar POST de login
- [ ] Registrar IP, headers e user-agent
- [ ] Estruturar logs em JSON Lines
- [ ] Adicionar rate limiting e tarpit (respostas lentas)
- [ ] Criar dashboard de visualização das capturas
- [ ] Empacotar em container Docker

---

## ⚖️ Licença e uso responsável

Projeto destinado a **pesquisa em segurança, ensino e defesa**. O autor não se responsabiliza pelo uso indevido. Ao implantar um honeypot:

- Nunca o exponha em uma rede sem isolamento adequado.
- Não armazene dados pessoais além do necessário.
- Respeite a legislação local (LGPD, GDPR etc.).
- Documente a autorização do ambiente onde o serviço será executado.

---

Feito com 🍯 para estudar o comportamento de atacantes.
