# 🔒 Global Solution — Módulo de Cibersegurança

<div align="center">

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![AES-256](https://img.shields.io/badge/AES--256--CBC-Criptografia-red?style=for-the-badge)
![SHA-256](https://img.shields.io/badge/SHA--256-Integridade-blue?style=for-the-badge)

</div>

---

| Campo | Detalhe |
|---|---|
| **Projeto** | **Pyros Vision** — Sistema de Detecção e Monitoramento de Incêndios Florestais |
| **Disciplina** | Cibersegurança — Prof. MSc. Oerton Fernandes |
| **Instituição** | FIAP — Curso de Engenharia de Software |
| **Equipe** | Gabriel Galerani (RM 557421) · Leonardo Taschin (RM 554583) · Gustavo Alves (RM 557876) |
| **Semestre** | 2026 — 1º Semestre |
| **Repositório C#** | [GS---C-](https://github.com/GabrielGaleraniAlmeida/GS---C-.git) |

---

## 📋 Sobre o Projeto

O **Pyros Vision** é um sistema integrado de detecção e resposta a incêndios florestais no Estado de São Paulo. A solução combina múltiplas fontes de dados:

- 🛰️ **Satélites NASA FIRMS** — Detecção térmica via sensores MODIS e VIIRS em órbita
- 📷 **Câmeras com IA** — Detecção visual com Roboflow YOLOv8
- 📡 **Sensores IoT** — ESP32 com DHT11 (temperatura/umidade) e MQ-2 (fumaça/gás)
- 🚁 **Frota de 8 Drones** — Despacho autônomo para combate rápido

Este repositório contém exclusivamente o **Módulo de Cibersegurança** integrado ao projeto, cumprindo os requisitos da disciplina.

---

## 🗂️ Estrutura do Repositório

```
GS-Ciber/
├── README.md                              ← Este arquivo
│
├── documento_tecnico.md                   ← Documento técnico (máx. 6 páginas)
│   ├── Seção 1: Identificação de Riscos e Ameaças (STRIDE)
│   ├── Seção 2: Controles de Segurança + Diagrama
│   ├── Seção 3: Implementação Prática (Criptografia AES-256)
│   ├── Seção 4: Integração com a GS e ODS
│   └── Seção 5: Organização e Repositório
│
├── implementacao/                         ← Código-fonte da implementação prática
│   ├── CriptografiaService.cs             ← 🔐 Criptografia AES-256-CBC (implementação principal)
│   ├── LogService.cs                      ← 📝 Audit Trail com hash SHA-256
│   ├── ICriptografia.cs                   ← Interface de contrato para criptografia
│   ├── SensorException.cs                 ← Exceção de validação de entrada (sensores)
│   └── FocoForaDeAreaException.cs         ← Exceção de validação geográfica
│
└── evidencias/                            ← Prints, logs e comprovações de execução
    ├── evidencia_criptografia.md          ← Output real da demonstração AES-256
    ├── evidencia_audit_log.md             ← Output real do sistema de logs
    ├── evidencia_validacao_entrada.md     ← Output real da validação com exceções
    └── execucao_completa.txt              ← Saída bruta completa do console
```

---

## 🔐 Como a Segurança foi Integrada ao Projeto

O módulo de cibersegurança foi **incorporado diretamente ao código C# do Pyros Vision**, garantindo que as proteções não fossem apenas teóricas, mas funcionais e demonstráveis em tempo de execução.

### 1. Criptografia de Dados Sensíveis (AES-256-CBC)

A classe `CriptografiaService.cs` implementa criptografia simétrica AES-256-CBC para proteger os dados transmitidos pelos sensores IoT (ESP32). Todo payload JSON contendo temperatura, umidade e concentração de fumaça é criptografado antes do armazenamento e transmissão:

```csharp
// Algoritmo: AES-256-CBC com PKCS7 padding
// Chave: 256 bits derivada via SHA-256
// IV: 128 bits derivado via MD5
public string Criptografar(string textoPlano)
{
    using var aes = Aes.Create();
    aes.Key = _chave;    // 32 bytes (SHA-256)
    aes.IV = _iv;        // 16 bytes (MD5)
    aes.Mode = CipherMode.CBC;
    aes.Padding = PaddingMode.PKCS7;

    using var encryptor = aes.CreateEncryptor();
    byte[] textoBytes = Encoding.UTF8.GetBytes(textoPlano);
    byte[] criptografado = encryptor.TransformFinalBlock(textoBytes, 0, textoBytes.Length);
    return Convert.ToBase64String(criptografado);
}
```

### 2. Trilha de Auditoria com Hashing de Integridade (SHA-256)

O `LogService.cs` registra todas as ações críticas do sistema (logins, detecções, despachos, operações de criptografia) em um arquivo `audit_log.txt`. Cada entrada recebe um **hash parcial SHA-256** que funciona como selo de integridade — se qualquer caractere do log for alterado, o hash não coincidirá mais:

```csharp
// Formato: [TIMESTAMP] [CATEGORIA] [USUÁRIO] mensagem | HASH: abc123...
string hash = _criptografia.GerarHash(logEntry);
string logComHash = $"{logEntry} | HASH: {hash[..16]}";
```

### 3. Validação de Entrada com Exceções Customizadas

Exceções específicas (`SensorException`, `FocoForaDeAreaException`) rejeitam dados malformados ou fora dos limites operacionais, impedindo ataques de injeção de dados nos sensores.

### 4. Controle de Acesso (IAM)

O sistema exige autenticação do operador no login, registrando tentativas de acesso (sucesso/falha) na trilha de auditoria para rastreabilidade.

---

## ▶️ Como Executar

Para ver o módulo de cibersegurança em ação, é necessário executar o projeto C# completo:

```bash
# Clone o repositório C#
git clone https://github.com/GabrielGaleraniAlmeida/GS---C-.git

# Entre na pasta
cd GS---C-

# Compile e execute
dotnet build
dotnet run --project src/PyrosVision.Console
```

No menu interativo:
- **Opção 6** → Demonstração isolada da criptografia AES-256 (gera evidências)
- **Opção 7** → Visualizar audit log com hashes SHA-256
- **Opção 8** → Demo completa (todas as funcionalidades + segurança)

---

## 📊 Mapeamento de Requisitos da Atividade

| Requisito | Pontos | Onde Encontrar |
|---|---|---|
| **Identificação de Riscos** | 25 | `documento_tecnico.md` — Seção 1 (STRIDE com 5 ativos) |
| **Controles de Segurança** | 25 | `documento_tecnico.md` — Seção 2 (4 controles + diagrama Mermaid) |
| **Implementação Prática** | 30 | `implementacao/` (código) + `evidencias/` (prints e logs) |
| **Integração GS e ODS** | 10 | `documento_tecnico.md` — Seção 4 (ODS 13 e 15) |
| **Organização e Clareza** | 10 | Estrutura organizada do repositório + README detalhado |
