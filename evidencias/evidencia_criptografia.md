# 🔐 Evidência 1 — Criptografia AES-256-CBC

> **Data de Execução:** 09/06/2026 — 02:21 UTC
> **Plataforma:** .NET 10.0 / C# / Windows 11
> **Arquivo de código:** [`CriptografiaService.cs`](../implementacao/CriptografiaService.cs)

---

## Captura do Console — Demonstração de Criptografia (Menu → Opção 6)

A saída abaixo foi capturada diretamente do console do sistema Pyros Vision durante a execução real do módulo de demonstração de criptografia:

```
╔══════════════════════════════════════════════════════════════╗
║        🔐  DEMONSTRAÇÃO DE CRIPTOGRAFIA AES-256            ║
║        Módulo de Cibersegurança — Pyros Vision              ║
╠══════════════════════════════════════════════════════════════╣
║                                                            ║
║  📋 DADO ORIGINAL (texto plano):                           ║
║  {"device_id":"ESP32-001","temperatura":42.5,"fumaca":320  ║
║  0,"nivel":"PERIGO","timestamp":"2026-06-09T02:21:09.7209  ║
║                                                            ║
║  🔒 DADO CRIPTOGRAFADO (AES-256-CBC + Base64):             ║
║  O0zSZxakyASBxyFmK4CCQxHYOXk+WX8d23ErtLJuDGKHYN+TNopJQ2QM  ║
║  o9Jp+27Mfil37WEa0wv2lxZ5bMI51d1S+j/6a6B9jd3nY47aCIPK3XQY  ║
║  zcSlwMx6NeF9SNsIpb89ilIgDBOhOynJ5k7cn0BGnwTzf+ci+JDWBvf1  ║
║  sxo=                                                      ║
║                                                            ║
║  🔓 DADO DESCRIPTOGRAFADO:                                 ║
║  {"device_id":"ESP32-001","temperatura":42.5,"fumaca":320  ║
║  0,"nivel":"PERIGO","timestamp":"2026-06-09T02:21:09.7209  ║
║                                                            ║
║  #️⃣ HASH SHA-256 (integridade):                             ║
║  abb9391593533b0fb1d6093d79077731a4ed79520365f43f5d45a962  ║
║  655464ef                                                  ║
║                                                            ║
║  ✅ Integridade verificada: True                            ║
║                                                            ║
╚══════════════════════════════════════════════════════════════╝
```

---

## Análise da Evidência

### O que está sendo demonstrado:

1. **Dado Original:** Um payload JSON real simulando uma leitura do sensor ESP32-001, contendo dados sensíveis de temperatura (42.5°C), concentração de fumaça (3200 ppm) e classificação de nível de risco ("PERIGO").

2. **Criptografia AES-256-CBC:** O payload é criptografado com o algoritmo AES-256 no modo CBC com padding PKCS7. O resultado é uma string Base64 completamente ilegível, demonstrando que os dados estão protegidos contra interceptação em trânsito.

3. **Descriptografia:** O texto cifrado é descriptografado com sucesso, retornando exatamente o payload JSON original. Isso comprova que o processo é reversível e funcional.

4. **Verificação de Integridade (SHA-256):**
   - Hash do texto original: `abb9391593533b0fb1d6093d79077731a4ed79520365f43f5d45a962655464ef`
   - Hash do texto descriptografado: `abb9391593533b0fb1d6093d79077731a4ed79520365f43f5d45a962655464ef`
   - Os hashes são **idênticos** → integridade confirmada ✅

### Onde esse controle se aplica no projeto:

Durante a operação normal do Pyros Vision, o `CriptografiaService` é utilizado para:
- Criptografar dados sensíveis de leitura dos sensores IoT antes do armazenamento
- Gerar hashes de integridade para logs de auditoria (usado pelo `LogService`)
- Proteger payloads de alerta durante a transmissão entre módulos

### Exemplo da criptografia em uso durante o monitoramento:

Na saída de execução real, cada alerta de incêndio detectado tem seu log **criptografado automaticamente**:

```
⚠️ [02:21:09] Alerta — Foco detectado próximo a São José do Rio Preto (310K) | Fonte: Satelite | (-20,9611, -49,3667)
  🔒 Log criptografado: NTmztI+hNuDZJUoHap+T3Vif/luHOlBpT26Bh3YuiAVFKCfdt7...

⚠️ [02:21:09] Alerta — Foco detectado próximo a Presidente Prudente (321K) | Fonte: Satelite | (-22,0211, -51,4951)
  🔒 Log criptografado: NTmztI+hNuDZJUoHap+T3YH8EKOggyubuw4nwmgIoTuVXyzqTe...

🚨 [02:21:09] Critico — Foco detectado próximo a Parque Estadual - Presidente Prudente (360K) | Fonte: Camera | (-22,0933, -51,4245)
  🔒 Log criptografado: NTmztI+hNuDZJUoHap+T3fyHF34XSu/iQkUHJfE4LoSQqFGwLj...
  🚨 🚁 Drone PYROS-D03 despachado para Parque Estadual - Presidente Prudente
```

> Cada texto criptografado é **diferente** entre si (apesar de terem prefixos similares devido ao IV fixo), comprovando que diferentes dados geram diferentes ciphertext.
