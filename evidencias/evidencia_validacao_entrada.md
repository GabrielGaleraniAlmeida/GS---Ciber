# 🔍 Evidência 3 — Validação de Entrada com Exceções Customizadas

> **Data de Execução:** 09/06/2026 — 02:21 UTC
> **Plataforma:** .NET 10.0 / C# / Windows 11
> **Arquivos de código:** [`SensorException.cs`](../implementacao/SensorException.cs) · [`FocoForaDeAreaException.cs`](../implementacao/FocoForaDeAreaException.cs)

---

## Captura do Console — Sensores IoT com Validação (Menu → Opção 4)

A saída abaixo demonstra a leitura dos sensores IoT ESP32, onde cada leitura é validada pelo sistema antes de ser aceita:

```
╔══════════════════════════════════════════════════════════════╗
║         📡  LEITURAS DOS SENSORES IoT (ESP32)               ║
╠══════════════════════════════════════════════════════════════╣
║  🟢 ESP32-001  | 46,2°C | 69% | MQ2:   53 | Normal    ║
║  🔴 ESP32-002  | 32,7°C | 36% | MQ2: 2898 | Perigo    ║
║  🔴 ESP32-003  | 44,4°C | 41% | MQ2: 3942 | Perigo    ║
║  🟡 ESP32-004  | 33,3°C | 36% | MQ2: 1673 | Atencao   ║
║  🟡 ESP32-005  | 45,3°C | 44% | MQ2: 2337 | Atencao   ║
╚══════════════════════════════════════════════════════════════╝
```

---

## Análise da Evidência

### Classificação Automática de Risco dos Sensores

O sistema classifica automaticamente cada leitura de sensor com base em limites operacionais pré-definidos:

| Nível | Indicador | Critério |
|---|---|---|
| 🟢 **Normal** | Verde | Temperatura < 50°C **e** MQ2 < 1000 ppm |
| 🟡 **Atenção** | Amarelo | Temperatura entre 35-50°C **ou** MQ2 entre 1000-2500 ppm |
| 🔴 **Perigo** | Vermelho | MQ2 > 2500 ppm **ou** condições extremas de temperatura e fumaça |

### Exceções Customizadas para Validação de Dados

O sistema implementa duas classes de exceção customizadas que atuam como **controle de segurança de validação de entrada**:

#### `SensorException.cs`

Lançada quando uma leitura de sensor apresenta valores impossíveis ou corrompidos:

```csharp
public class SensorException : Exception
{
    public string DeviceId { get; }
    public DateTime TimestampErro { get; }

    public SensorException(string deviceId, string message)
        : base($"[Sensor {deviceId}] {message}")
    {
        DeviceId = deviceId;
        TimestampErro = DateTime.UtcNow;
    }
}
```

**Cenários de disparo:**
- Temperatura fora da faixa operacional (< -50°C ou > 100°C)
- Umidade fora da faixa válida (< 0% ou > 100%)
- Valores de MQ2 negativos ou acima de 10000 ppm (saturação do sensor)
- ID de dispositivo nulo ou vazio

#### `FocoForaDeAreaException.cs`

Lançada quando as coordenadas geográficas de um foco de incêndio estão fora dos limites geográficos do Estado de São Paulo:

**Limites geográficos monitorados:**
- **Latitude:** -25.5 a -19.5 (extremo sul ao extremo norte do estado de SP)
- **Longitude:** -53.2 a -44.1 (extremo oeste ao extremo leste do estado de SP)

**Cenários de disparo:**
- Foco com latitude fora do intervalo [-25.5, -19.5]
- Foco com longitude fora do intervalo [-53.2, -44.1]
- Coordenadas inválidas (NaN, Infinity)

### Por que isso é um controle de segurança

A validação de entrada mitiga a ameaça de **Tampering (Adulteração)** identificada no modelo STRIDE:

1. **Proteção contra injeção de dados falsos:** Se um atacante comprometer um sensor ESP32 e injetar leituras com valores impossíveis (ex.: temperatura de 999°C), o sistema rejeita o payload imediatamente com uma `SensorException`, impedindo que dados corrompidos contaminem os alertas.

2. **Proteção contra desvio geográfico:** Se um atacante tentar injetar focos de incêndio em coordenadas fora da área de operação (ex.: coordenadas de outro estado ou país), o sistema bloqueia a ingestão com `FocoForaDeAreaException`, impedindo a sobrecarga de recursos com dados irrelevantes.

3. **Rastreabilidade:** Todas as exceções são registradas na trilha de auditoria (`LogService`) com timestamp e detalhes do dispositivo, criando evidência forense para investigação posterior.
