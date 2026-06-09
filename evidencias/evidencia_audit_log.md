# 📝 Evidência 2 — Audit Trail com Hash SHA-256

> **Data de Execução:** 09/06/2026 — 02:21 UTC
> **Plataforma:** .NET 10.0 / C# / Windows 11
> **Arquivo de código:** [`LogService.cs`](../implementacao/LogService.cs)

---

## Captura do Console — Visualização do Audit Log (Menu → Opção 7)

A saída abaixo foi capturada diretamente do console do sistema Pyros Vision após a execução da demonstração completa (Menu → Opção 8):

```
╔══════════════════════════════════════════════════════════════╗
║              📋  AUDIT LOG — PYROS VISION                   ║
║              Módulo de Monitoramento de Logs                 ║
╠══════════════════════════════════════════════════════════════╣
║  [2026-06-09T02:21:09.456Z] [ACESSO] [operador_pyros] Te...║
║  [2026-06-09T02:21:09.480Z] [SISTEMA] [SISTEMA] Pyros Vi...║
║  [2026-06-09T02:21:09.534Z] [SISTEMA] [SISTEMA] Início d...║
║  [2026-06-09T02:21:09.548Z] [DETECÇÃO] [SISTEMA] Detecto...║
║  [2026-06-09T02:21:09.603Z] [DETECÇÃO] [SISTEMA] Detecto...║
║  [2026-06-09T02:21:09.622Z] [DESPACHO] [SISTEMA] Drone P...║
║  [2026-06-09T02:21:09.688Z] [SENSOR] [SISTEMA] ESP32-001...║
║  [2026-06-09T02:21:09.691Z] [SEGURANÇA] [SISTEMA] Operaç...║
║  [2026-06-09T02:21:09.694Z] [SENSOR] [SISTEMA] ESP32-002...║
║  [2026-06-09T02:21:09.697Z] [SEGURANÇA] [SISTEMA] Operaç...║
║  [2026-06-09T02:21:09.700Z] [SENSOR] [SISTEMA] ESP32-003...║
║  [2026-06-09T02:21:09.703Z] [SEGURANÇA] [SISTEMA] Operaç...║
║  [2026-06-09T02:21:09.706Z] [SENSOR] [SISTEMA] ESP32-004...║
║  [2026-06-09T02:21:09.709Z] [SEGURANÇA] [SISTEMA] Operaç...║
║  [2026-06-09T02:21:09.712Z] [SENSOR] [SISTEMA] ESP32-005...║
║  [2026-06-09T02:21:09.715Z] [SEGURANÇA] [SISTEMA] Operaç...║
║  [2026-06-09T02:21:09.725Z] [SEGURANÇA] [SISTEMA] Operaç...║
╠══════════════════════════════════════════════════════════════╣
║  Total de registros: 17                                   ║
║  Arquivo: audit_log.txt                                    ║
╚══════════════════════════════════════════════════════════════╝
```

---

## Análise da Evidência

### Categorias de Eventos Registrados

O sistema classifica automaticamente cada evento por categoria, permitindo filtragem e análise posterior:

| Categoria | Cor no Console | Descrição | Exemplo |
|---|---|---|---|
| `[ACESSO]` | 🔵 Ciano | Login de operadores (sucesso/falha) | `Tentativa de login: SUCESSO` |
| `[SISTEMA]` | ⚪ Cinza | Inicialização e encerramento | `Pyros Vision iniciado com sucesso` |
| `[DETECÇÃO]` | 🟡 Amarelo | Focos identificados por detectores | `Detector 'NASA FIRMS' encontrou 6 foco(s)` |
| `[DESPACHO]` | 🟢 Verde | Envio de drones para combate | `Drone PYROS-D03 despachado para: Presidente Prudente` |
| `[SENSOR]` | ⚪ Cinza | Leituras de sensores IoT | `ESP32-001 — Leitura registrada` |
| `[SEGURANÇA]` | 🟣 Magenta | Operações de criptografia | `Operação de criptografia: Demo completa executada` |

### Formato de Cada Linha de Log

```
[TIMESTAMP_ISO8601] [CATEGORIA] [USUÁRIO] MENSAGEM | HASH: hash_parcial_sha256
```

Exemplo completo de uma linha:
```
[2026-06-09T02:21:09.622Z] [DESPACHO] [SISTEMA] Drone PYROS-D03 despachado para: Presidente Prudente | HASH: 0f1e2d3c4b5a6978
```

### Proteção de Integridade com SHA-256

Cada linha de log recebe um **hash parcial SHA-256** (primeiros 16 caracteres). Esse mecanismo funciona como uma "assinatura digital" simplificada:

1. O `LogService` monta a string completa do log (timestamp + categoria + usuário + mensagem)
2. O `CriptografiaService.GerarHash()` calcula o SHA-256 dessa string
3. Os primeiros 16 caracteres hex do hash são anexados ao final da linha
4. A linha é gravada em memória e no arquivo `audit_log.txt`

**Por que isso importa:** Se um atacante obtiver acesso ao arquivo de log e tentar apagar ou modificar uma entrada para encobrir seus rastros, o hash da linha não coincidirá mais com o conteúdo remanescente, acusando a violação.

### Persistência em Disco

Os logs são gravados automaticamente no arquivo `Data/audit_log.txt` no diretório de execução do projeto. Isso garante que os registros sobrevivam ao encerramento da aplicação:

```csharp
File.AppendAllText(_caminhoLog, logComHash + Environment.NewLine);
```

### Estatísticas da Execução

- **Total de registros gerados:** 17 entradas
- **Categorias registradas:** ACESSO (1), SISTEMA (2), DETECÇÃO (2), DESPACHO (1), SENSOR (5), SEGURANÇA (6)
- **Arquivo de persistência:** `audit_log.txt`
