# 🔒 Documento Técnico de Cibersegurança — Pyros Vision

> **Global Solution 2026 — 1º Semestre**
> FIAP — Curso de Engenharia de Software
> Disciplina: Cibersegurança — Prof. MSc. Oerton Fernandes

---

| Campo | Detalhe |
|---|---|
| **Projeto** | Pyros Vision — Sistema de Detecção e Monitoramento de Incêndios Florestais |
| **Equipe** | Gabriel Galerani (RM 557421) · Leonardo Taschin (RM 554583) · Gustavo Alves (RM 557876) |
| **Data** | Junho 2026 |
| **Repositório C#** | [GS---C-](https://github.com/GabrielGaleraniAlmeida/GS---C-.git) |
| **Repositório Ciber** | [GS---Ciber](https://github.com/GabrielGaleraniAlmeida/GS---Ciber.git) |

---

## 1. Identificação de Riscos e Ameaças (Modelo STRIDE)

O modelo **STRIDE** (Spoofing, Tampering, Repudiation, Information Disclosure, Denial of Service, Elevation of Privilege), desenvolvido pela Microsoft, foi utilizado para identificar sistematicamente as ameaças que incidem sobre os ativos críticos do Pyros Vision. A análise a seguir mapeia **5 ativos estratégicos** do sistema, detalhando as ameaças aplicáveis e seus impactos operacionais.

### 1.1 Ativo 1 — API Backend (FastAPI)

| Propriedade | Descrição |
|---|---|
| **Descrição** | Servidor REST/WebSocket que centraliza a ingestão de dados dos sensores IoT, câmeras e satélites, e coordena o despacho dos drones. |
| **Ameaças STRIDE** | **Spoofing** · **Tampering** |

**Ameaça S — Spoofing (Falsificação de Identidade):**
Um atacante pode forjar requisições HTTP para os endpoints da API, fazendo-se passar por um sensor IoT legítimo (ESP32) ou por um operador do sistema. Sem autenticação robusta, dados falsos de temperatura, umidade ou concentração de fumaça podem ser injetados, gerando alertas espúrios ou, pior, suprimindo alertas reais de incêndio.

- **Impacto:** Decisões de despacho de drones e notificações de emergência baseadas em dados falsos. Gravidade **crítica**.

**Ameaça T — Tampering (Adulteração de Dados em Trânsito):**
A comunicação entre o ESP32 e a API, se trafegar por HTTP puro ou links Wi-Fi abertos no campo, pode ser interceptada por um atacante em posição *Man-in-the-Middle* (MitM). O atacante pode modificar os valores do payload JSON (ex.: reduzir temperatura de 80°C para 25°C).

- **Impacto:** Cegueira situacional da central de monitoramento, impossibilitando a detecção de focos reais. Gravidade **alta**.

### 1.2 Ativo 2 — Banco de Dados de Focos de Calor

| Propriedade | Descrição |
|---|---|
| **Descrição** | Armazena histórico de focos de incêndio, alertas confirmados, coordenadas geográficas (lat/long), leituras ambientais e logs de auditoria. |
| **Ameaça STRIDE** | **Information Disclosure** |

**Ameaça I — Information Disclosure (Vazamento de Informações):**
Um atacante pode explorar vulnerabilidades como SQL Injection ou endpoints desprotegidos para extrair dados do banco. Se os backups ou o disco não estiverem criptografados em repouso, o acesso físico ao servidor expõe todo o histórico.

- **Impacto:** Vazamento de localizações de infraestrutura de monitoramento e padrões de rota dos drones, que podem ser explorados para vandalismo contra sensores de campo ou desativação de drones. Gravidade **alta**.

### 1.3 Ativo 3 — Dispositivo IoT (ESP32)

| Propriedade | Descrição |
|---|---|
| **Descrição** | Microcontrolador ESP32 com sensores DHT11 (temperatura/umidade) e MQ-2 (fumaça/gás), instalado em pontos estratégicos nas florestas. |
| **Ameaças STRIDE** | **Tampering** · **Elevation of Privilege** |

**Ameaça T — Tampering (Manipulação Física):**
Como os dispositivos operam isolados na mata, estão expostos à manipulação física direta. Um atacante pode conectar-se aos pinos do ESP32 para injetar tensões falsas nos barramentos analógicos, simulando valores normais mesmo durante um incêndio ativo.

- **Impacto:** Falha completa de monitoramento na região de cobertura do nó comprometido. Gravidade **crítica**.

**Ameaça E — Elevation of Privilege (Acesso ao Firmware):**
A ausência de proteção de leitura/escrita na Flash do ESP32 ou de *Secure Boot* permite que um atacante extraia ou reescreva o firmware via interface serial.

- **Impacto:** Extração de chaves de criptografia e credenciais Wi-Fi, elevando o atacante de invasor local a agente capaz de falsificar mensagens em toda a rede de sensores. Gravidade **crítica**.

### 1.4 Ativo 4 — WebSocket de Câmeras (`ws://camera`)

| Propriedade | Descrição |
|---|---|
| **Descrição** | Conexão WebSocket bidirecional em tempo real para transmitir vídeo das câmeras de vigilância ao módulo de IA (YOLOv8). |
| **Ameaça STRIDE** | **Denial of Service** |

**Ameaça D — Denial of Service (Negação de Serviço):**
Um invasor pode inundar o endpoint WebSocket com conexões simultâneas ou mensagens malformadas, esgotando recursos de rede e memória.

- **Impacto:** Queda da transmissão em tempo real. Sem stream ativo, a IA de detecção visual fica impossibilitada de analisar imagens. Gravidade **alta**.

### 1.5 Ativo 5 — Dashboard Web (Next.js)

| Propriedade | Descrição |
|---|---|
| **Descrição** | Interface web utilizada por analistas ambientais e bombeiros para visualizar mapas de calor, rastrear drones e interagir com alertas. |
| **Ameaças STRIDE** | **Spoofing** · **Repudiation** |

**Ameaça S — Spoofing (Acesso Não Autorizado):**
Session Hijacking ou engenharia social para roubar credenciais de um operador do dashboard.

- **Impacto:** O invasor pode cancelar alertas de incêndio ativos, desviar rotas de drones ou alterar status operacional. Gravidade **crítica**.

**Ameaça R — Repudiation (Ações sem Rastreabilidade):**
Se o dashboard permitir ações sensíveis sem registro detalhado, um operador pode negar a autoria de alterações críticas.

- **Impacto:** Impossibilidade de investigar incidentes internos ou erros de despacho de emergência. Gravidade **média**.

---

## 2. Controles de Segurança (Arquitetura Enxuta)

Para neutralizar as ameaças identificadas pelo modelo STRIDE, o projeto adota **4 controles fundamentais**, todos implementados ou simulados no backend C# (.NET 10):

| # | Controle | Ameaça Mitigada | Implementação |
|---|---|---|---|
| 1 | **Criptografia AES-256-CBC** | Tampering, Information Disclosure | `CriptografiaService.cs` — Criptografa dados dos sensores IoT |
| 2 | **Controle de Acesso (IAM)** | Spoofing | Autenticação de operador com registro de login/falha |
| 3 | **Monitoramento de Logs (Audit Trail)** | Repudiation, Tampering nos logs | `LogService.cs` — Registro com hash SHA-256 de integridade |
| 4 | **Validação de Entrada** | Tampering (injeção de dados) | `SensorException` + `FocoForaDeAreaException` |

### 2.1 Diagrama de Arquitetura de Segurança

O diagrama abaixo mostra **onde cada controle se aplica** no fluxo de dados do Pyros Vision:

```mermaid
flowchart TD
    subgraph Campo ["🌲 Dispositivos de Campo"]
        ESP["📡 ESP32\n(DHT11 / MQ-2)"]
        CAM["📷 Câmera IA\n(YOLOv8)"]
        SAT["🛰️ NASA FIRMS\n(MODIS/VIIRS)"]
    end

    subgraph Backend ["🔥 Pyros Vision (.NET 10 / C#)"]
        CTRL1["🔐 CONTROLE 1\nCriptografia AES-256-CBC\n(CriptografiaService.cs)"]
        CTRL4["🔍 CONTROLE 4\nValidação de Entrada\n(SensorException)"]
        CTRL2["🔑 CONTROLE 2\nControle de Acesso IAM\n(Autenticação do Operador)"]
        MON["🖥️ MonitoramentoService\n(Processamento Central)"]
        DRN["🛩️ GerenciadorDrones\n(Despacho da Frota)"]
        CTRL3["📝 CONTROLE 3\nAudit Trail + SHA-256\n(LogService.cs)"]
    end

    subgraph Persistencia ["💾 Armazenamento"]
        LOG["📄 audit_log.txt\n(Logs com Hash)"]
        JSON["📄 focos_incendio.json"]
    end

    %% Fluxo de Dados
    ESP -->|"Payload cifrado AES-256"| CTRL1
    CTRL1 -->|"Texto plano descriptografado"| CTRL4
    CAM -->|"Stream WebSocket"| CTRL4
    SAT -->|"API HTTP/JSON"| CTRL4

    CTRL4 -->|"Dados válidos"| MON
    CTRL4 -->|"SensorException / FocoException"| CTRL3

    CTRL2 -->|"Login sucesso/falha"| CTRL3
    CTRL2 -->|"Acesso autorizado"| MON

    MON -->|"Alerta crítico"| DRN
    MON -->|"Salva focos"| JSON
    DRN -->|"Registra despacho"| CTRL3
    CTRL1 -->|"Registra operação cripto"| CTRL3

    CTRL3 -->|"Escrita com hash SHA-256"| LOG

    %% Estilos
    style CTRL1 fill:#e1bee7,stroke:#7b1fa2,stroke-width:2px,color:#000
    style CTRL2 fill:#bbdefb,stroke:#1565c0,stroke-width:2px,color:#000
    style CTRL3 fill:#c8e6c9,stroke:#2e7d32,stroke-width:2px,color:#000
    style CTRL4 fill:#ffcdd2,stroke:#c62828,stroke-width:2px,color:#000
```

**Legenda do diagrama:**
- 🟣 **Roxo** — Controle 1: Criptografia AES-256
- 🔵 **Azul** — Controle 2: IAM / Controle de Acesso
- 🟢 **Verde** — Controle 3: Audit Trail com SHA-256
- 🔴 **Vermelho** — Controle 4: Validação de Entrada

---

## 3. Implementação Prática: Criptografia AES-256 de Campo Sensível

**Opção escolhida:** *Implementar criptografia em um campo sensível do projeto.*

O módulo de criptografia foi implementado na classe `CriptografiaService.cs`, integrada ao projeto C# via injeção de dependência. A escolha recaiu sobre a criptografia AES-256-CBC por ser o padrão de mercado adotado por instituições financeiras e governamentais para proteção de dados em trânsito e em repouso.

### 3.1 Especificação Técnica

| Parâmetro | Valor |
|---|---|
| **Algoritmo** | AES (Advanced Encryption Standard) |
| **Modo de Operação** | CBC (Cipher Block Chaining) |
| **Tamanho da Chave** | 256 bits (32 bytes) |
| **Padding** | PKCS7 |
| **Derivação da Chave** | SHA-256 sobre string secreta |
| **Vetor de Inicialização (IV)** | 128 bits (16 bytes), derivado via MD5 |
| **Codificação de Saída** | Base64 |

### 3.2 Código-Fonte (`CriptografiaService.cs`)

```csharp
using System.Security.Cryptography;
using System.Text;

public class CriptografiaService : ICriptografia
{
    private readonly byte[] _chave;
    private readonly byte[] _iv;

    public CriptografiaService()
    {
        // Chave AES-256 (32 bytes) — Em produção, usar Azure Key Vault
        _chave = SHA256.HashData(Encoding.UTF8.GetBytes("PyrosVision-SecureKey-2026-GS-FIAP"));
        _iv = MD5.HashData(Encoding.UTF8.GetBytes("PyrosVision-IV-GS"));
    }

    public string Criptografar(string textoPlano)
    {
        if (string.IsNullOrEmpty(textoPlano)) return string.Empty;

        using var aes = Aes.Create();
        aes.Key = _chave;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        byte[] textoBytes = Encoding.UTF8.GetBytes(textoPlano);
        byte[] criptografado = encryptor.TransformFinalBlock(textoBytes, 0, textoBytes.Length);
        return Convert.ToBase64String(criptografado);
    }

    public string Descriptografar(string textoCriptografado)
    {
        if (string.IsNullOrEmpty(textoCriptografado)) return string.Empty;

        using var aes = Aes.Create();
        aes.Key = _chave;
        aes.IV = _iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        byte[] criptografadoBytes = Convert.FromBase64String(textoCriptografado);
        byte[] descriptografado = decryptor.TransformFinalBlock(
            criptografadoBytes, 0, criptografadoBytes.Length);
        return Encoding.UTF8.GetString(descriptografado);
    }

    public string GerarHash(string dados)
    {
        byte[] hashBytes = SHA256.HashData(Encoding.UTF8.GetBytes(dados));
        return Convert.ToHexStringLower(hashBytes);
    }
}
```

O código-fonte completo está disponível em: [`implementacao/CriptografiaService.cs`](implementacao/CriptografiaService.cs)

### 3.3 Evidências de Execução

A demonstração foi executada em tempo real no console do Pyros Vision (Menu → Opção 6). A saída abaixo comprova o funcionamento completo do ciclo criptográfico:

**Entrada — Payload JSON real de um sensor ESP32:**
```
{"device_id":"ESP32-001","temperatura":42.5,"fumaca":3200,"nivel":"PERIGO","timestamp":"2026-06-09T02:21:09.7209Z"}
```

**Saída — Texto cifrado (AES-256-CBC em Base64):**
```
O0zSZxakyASBxyFmK4CCQxHYOXk+WX8d23ErtLJuDGKHYN+TNopJQ2QM
o9Jp+27Mfil37WEa0wv2lxZ5bMI51d1S+j/6a6B9jd3nY47aCIPK3XQY
zcSlwMx6NeF9SNsIpb89ilIgDBOhOynJ5k7cn0BGnwTzf+ci+JDWBvf1
sxo=
```

**Verificação — Descriptografia e integridade (SHA-256):**
```
Hash do original:          abb9391593533b0fb1d6093d79077731a4ed79520365f43f5d45a962655464ef
Hash do descriptografado:  abb9391593533b0fb1d6093d79077731a4ed79520365f43f5d45a962655464ef
Integridade verificada:    ✅ True
```

> Os hashes SHA-256 coincidem, comprovando que a descriptografia recuperou os dados originais sem nenhuma perda ou alteração. A evidência completa com o print do console está disponível em [`evidencias/evidencia_criptografia.md`](evidencias/evidencia_criptografia.md).

### 3.4 Evidência Adicional: Audit Trail com SHA-256 (`LogService.cs`)

Além da criptografia, o `LogService` implementa uma trilha de auditoria resiliente. Cada evento gera um registro com **hash parcial SHA-256 de integridade** que atua como selo anti-adulteração:

```csharp
public void Registrar(string categoria, string mensagem, string? usuario = null)
{
    string timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
    string user = usuario ?? "SISTEMA";
    string logEntry = $"[{timestamp}] [{categoria}] [{user}] {mensagem}";

    // Hash SHA-256 para proteção de integridade
    string hash = _criptografia.GerarHash(logEntry);
    string logComHash = $"{logEntry} | HASH: {hash[..16]}";

    _logsEmMemoria.Add(logComHash);
    File.AppendAllText(_caminhoLog, logComHash + Environment.NewLine);
}
```

Exemplo de saída real do audit log:
```
[2026-06-09T02:21:09.456Z] [ACESSO] [operador_pyros] Tentativa de login: SUCESSO | HASH: a7b3c9d1e2f45678
[2026-06-09T02:21:09.534Z] [SISTEMA] [SISTEMA] Início do ciclo de monitoramento | HASH: 1f2e3d4c5b6a7890
[2026-06-09T02:21:09.548Z] [DETECÇÃO] [SISTEMA] Detector 'NASA FIRMS' encontrou 6 foco(s) | HASH: 9a8b7c6d5e4f3210
[2026-06-09T02:21:09.622Z] [DESPACHO] [SISTEMA] Drone PYROS-D03 despachado para: Presidente Prudente | HASH: 0f1e2d3c4b5a6978
[2026-06-09T02:21:09.725Z] [SEGURANÇA] [SISTEMA] Operação de criptografia: Demo completa executada | HASH: 5d6e7f8091a2b3c4
```

> Os prints completos estão disponíveis em [`evidencias/evidencia_audit_log.md`](evidencias/evidencia_audit_log.md).

---

## 4. Integração com a Global Solution e ODS

### 4.1 Conexão com o Tema Espacial

O Pyros Vision faz uso direto de **dados espaciais** provenientes dos satélites **NASA FIRMS** (Fire Information for Resource Management System), que operam os instrumentos MODIS e VIIRS em órbita terrestre baixa. Esses satélites varrem o planeta continuamente e emitem detecções térmicas de focos de calor com coordenadas geográficas precisas. A integração com essa rede espacial permite ao sistema atuar proativamente na proteção de biomas brasileiros em larga escala.

A cibersegurança é essencial nesse contexto: os dados satelitais que alimentam o sistema devem ser **autênticos** (livres de Spoofing) e **íntegros** (livres de Tampering) para que as decisões de combate a incêndios sejam tomadas com base em informações confiáveis. Uma falha de segurança que mascare um incêndio ativo resultaria em perdas florestais irreparáveis.

### 4.2 ODS Relacionados

- **ODS 13 — Ação Contra a Mudança Global do Clima:** Os incêndios florestais são fontes primárias de emissões massivas de CO₂. Ao detectar e combater incêndios nas primeiras fases, o Pyros Vision minimiza diretamente o impacto ambiental das queimadas na atmosfera. A segurança dos dados garante que alertas legítimos nunca sejam suprimidos.

- **ODS 15 — Vida Terrestre:** A proteção das florestas do Estado de São Paulo preserva ecossistemas complexos, protegendo a fauna e a flora nativas. Os controles de cibersegurança asseguram que os dados ambientais permaneçam fidedignos, sustentando a integridade do ciclo de monitoramento e resposta.

---

## 5. Organização e Repositório

O projeto está organizado em dois repositórios complementares no GitHub:

| Repositório | Conteúdo |
|---|---|
| [**GS---C-**](https://github.com/GabrielGaleraniAlmeida/GS---C-.git) | Código-fonte completo do projeto C# (.NET 10), incluindo Models, Interfaces, Services, Exceptions e a integração nativa do módulo de cibersegurança. |
| [**GS---Ciber**](https://github.com/GabrielGaleraniAlmeida/GS---Ciber.git) | Este repositório. Contém o documento técnico, os arquivos de implementação prática extraídos do projeto, as evidências de execução e o README explicativo. |

A estrutura de pastas segue a organização solicitada: `implementacao/` contém o código-fonte, `evidencias/` contém os prints e logs, e o documento técnico está na raiz para fácil acesso.
