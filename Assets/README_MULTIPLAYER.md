# 🌐 Sistema Multiplayer - Xadrez 3D

## ⚡ Início Rápido

### 1. Instalar Pacote Obrigatório

```
Window > Package Manager > Unity Registry
Procure: "Netcode for GameObjects"
Clique em Install (versão 1.8.0+)
```

### 2. Aguardar Recompilação

Após instalar, o Unity vai recompilar e ativar automaticamente o multiplayer.

### 3. Configurar Cena

Execute os passos detalhados em `/Assets/MULTIPLAYER_SETUP.txt`

---

## 📁 Arquivos Criados

### Scripts Multiplayer
- `/Assets/Scripts/NetworkManager.cs` - Gerenciador de conexões
- `/Assets/Scripts/ChessNetworkBehaviour.cs` - Lógica de rede do xadrez
- `/Assets/Scripts/MultiplayerMenuUI.cs` - Interface multiplayer
- `/Assets/Scripts/Editor/NetcodeDefineSymbol.cs` - Detecta pacote automaticamente

### Modificações
- `/Assets/Scripts/BoardManager.cs` - Adicionado `NetworkMove()` e modo multiplayer
- `/Assets/Scripts/ModernMenuUI.cs` - Adicionado botão multiplayer

### Documentação
- `/Assets/MULTIPLAYER_SETUP.txt` - Guia completo de setup
- `/Assets/README_MULTIPLAYER.md` - Este arquivo

---

## 🎮 Como Jogar Multiplayer

### Teste Local (Mesmo PC)

1. **Build do jogo**: `File > Build Settings > Build`
2. **Execute o build** (será o Host)
3. **No Unity Editor**, entre em Play Mode (será o Client)
4. **No Build**: Menu > Multiplayer > Host
5. **No Editor**: Menu > Multiplayer > Join
6. Quando conectar, o jogo inicia!

### Rede Local (2 PCs)

1. **PC 1 (Host)**: Build > Executar > Menu > Multiplayer > Host
2. **PC 2 (Client)**: Build > Executar > Menu > Multiplayer > Join
3. Ambos devem estar na mesma rede local
4. Porta padrão: 7777 (verifique firewall)

### Online (Internet)

Para jogar pela internet, você precisa:
- Configurar **Unity Relay** (veja guia completo), OU
- Configurar **Port Forwarding** no roteador (porta 7777)

Veja instruções detalhadas em `/Assets/MULTIPLAYER_SETUP.txt`

---

## ✅ Status Atual

- [x] Scripts de rede criados
- [x] Integração com BoardManager
- [x] Interface multiplayer básica
- [x] Validação server-side
- [x] Sincronização de movimentos
- [x] Detecção automática do pacote Netcode
- [ ] Unity Relay integration (requer setup manual)
- [ ] Sistema de Lobby
- [ ] Chat
- [ ] Reconnection handling

---

## 🐛 Problemas Comuns

**Multiplayer não funciona:**
→ Instalou o pacote "Netcode for GameObjects"?

**Client não conecta:**
→ Firewall bloqueando porta 7777?
→ Ambos na mesma rede?

**Movimentos não sincronizam:**
→ ChessNetworkController está na cena?
→ Tem componente NetworkObject?

---

## 📚 Documentação Completa

Veja `/Assets/MULTIPLAYER_SETUP.txt` para:
- Setup detalhado da cena
- Configuração Unity Relay
- Troubleshooting completo
- Próximos passos e melhorias

---

## 🔗 Links Úteis

- [Unity Netcode Docs](https://docs-multiplayer.unity3d.com/)
- [Unity Relay Service](https://docs.unity.com/relay/)
- [Multiplayer Best Practices](https://docs-multiplayer.unity3d.com/netcode/current/learn/best-practices/)

---

**Criado para Unity 6.0** | Última atualização: 2024
