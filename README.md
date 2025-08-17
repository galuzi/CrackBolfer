# 🚀 Instruções de Uso - CrackBolfer

## 📋 Pré-requisitos
- Windows 10/11
- .NET 6.0 ou superior
- Visual Studio 2022 ou VS Code
- Acesso de administrador (para instalação do cliente)

## 🏗️ Como Compilar e Executar

### 1. Compilar a Solução
```bash
# Na pasta raiz do projeto
dotnet build CrackBolfer.sln
```

### 2. Executar o Cliente (Máquina Alvo)
```bash
# Compilar o cliente
dotnet build Client/CrackBolfer.Client.csproj

# Executar (será executado em background)
cd Client/bin/Debug/net6.0-windows
CrackBolfer.Client.exe
```

### 3. Executar o Painel de Controle (Máquina Controladora)
```bash
# Compilar o painel
dotnet build WebPanel/CrackBolfer.WebPanel.csproj

# Executar
cd WebPanel/bin/Debug/net6.0-windows
CrackBolfer.WebPanel.exe
```

## 🔧 Configuração

### Configuração do Cliente
1. **Instalação**: Execute o cliente na máquina alvo
2. **Porta**: Por padrão, o cliente escuta na porta 8888
3. **Firewall**: Certifique-se de que a porta 8888 está liberada
4. **Execução**: O cliente roda em background sem interface visível

### Configuração do Painel
1. **IP Address**: Digite o IP da máquina alvo
2. **Porta**: Digite a porta (padrão: 8888)
3. **Conexão**: Clique em "Conectar"

## 🎮 Funcionalidades do Painel

### 📺 Controles Básicos
- **Capturar Tela**: Captura a tela atual da máquina alvo
- **Executar Bypass**: Sistema completo de limpeza de rastros
- **Comandos do Sistema**: Execução de comandos personalizados

### 🔧 Operações Avançadas

#### 🖥️ **Controle do Sistema**
- **📁 Criar 5 Pastas**: Cria 5 pastas na área de trabalho
- **⏻ Desligar PC**: Desliga o computador remoto
- **🔄 Reiniciar PC**: Reinicia o computador remoto
- **🔒 Bloquear PC**: Bloqueia a sessão do usuário

#### 💀 **Controle de Processos**
- **💀 Matar Explorer**: Finaliza o processo Explorer
- **🚀 Iniciar Explorer**: Inicia o processo Explorer
- **💀 Matar Processo**: Finaliza um processo específico
- **🚀 Iniciar Processo**: Inicia um processo específico

#### 🧹 **Limpeza e Segurança**
- **🗑️ Limpar Lixeira**: Remove todos os arquivos da lixeira
- **📸 Screenshot**: Captura e salva screenshot
- **🔥 Desativar Firewall**: Desativa o firewall do Windows

#### 🎨 **Controle de Interface**
- **🙈 Ocultar Barra**: Oculta a barra de tarefas
- **👁️ Mostrar Barra**: Mostra a barra de tarefas
- **🖼️ Mudar Papel**: Altera o papel de parede

#### ⚠️ **Controle de Segurança**
- **⚠️ Desativar UAC**: Desativa o Controle de Conta de Usuário
- **✅ Ativar UAC**: Ativa o Controle de Conta de Usuário
- **🛡️ Desativar Defender**: Desativa o Windows Defender

#### 👤 **Gestão de Usuários e Serviços**
- **👤 Criar Usuário**: Cria novo usuário no sistema
- **🔧 Instalar Serviço**: Instala novo serviço do Windows

## 🔒 Sistema de Bypass

### Tipos de Limpeza Disponíveis
- `ClearAllTraces`: Limpa todos os rastros
- `ClearEventLogs`: Limpa logs do sistema
- `ClearTempFiles`: Limpa arquivos temporários
- `ClearRecentFiles`: Limpa arquivos recentes
- `ClearBrowserHistory`: Limpa histórico de navegadores
- `ClearWindowsLogs`: Limpa logs do Windows
- `ClearRegistryTraces`: Limpa rastros do registro
- `ClearNetworkTraces`: Limpa rastros de rede

### Modo Deep Clean
- **Ativado por padrão**
- **Limpeza mais profunda** de arquivos e registros
- **Maior tempo de execução** mas limpeza mais completa

## 📱 Interface do Usuário

### Design Windows 11
- **Cores escuras** para melhor visibilidade
- **Bordas arredondadas** e sombras
- **Ícones modernos** e responsivos
- **Layout intuitivo** e organizado

### Painéis Principais
1. **Painel de Conexão**: Configuração de IP e porta
2. **Controles Básicos**: Funcionalidades essenciais
3. **Operações Avançadas**: Funcionalidades avançadas com scroll
4. **Display da Tela**: Visualização remota ampliada
5. **Lista de Logs**: Histórico de atividades em tempo real

## 🚨 Solução de Problemas

### Problemas de Conexão
1. **Verifique o IP**: Confirme se o IP está correto
2. **Verifique a porta**: Padrão é 8888
3. **Firewall**: Libere a porta no firewall
4. **Cliente ativo**: Certifique-se de que o cliente está rodando

### Problemas de Captura
1. **Qualidade**: Reduza a qualidade se houver problemas
2. **Buffer**: Aumente o tamanho do buffer se necessário
3. **Conexão**: Verifique se a conexão está estável

### Problemas de Bypass
1. **Permissões**: Execute como administrador
2. **Antivírus**: Desative temporariamente se necessário
3. **Logs**: Verifique os logs para erros específicos

### Problemas de Operações Avançadas
1. **Privilégios**: Algumas operações requerem admin
2. **Serviços**: Verifique se os serviços estão ativos
3. **Processos**: Confirme nomes de processos corretos

## ⚠️ Avisos Importantes

### Uso Responsável
- **APENAS** para fins educacionais
- **APENAS** em máquinas de sua propriedade
- **NUNCA** use em sistemas de terceiros
- **RESPEITE** as leis de segurança cibernética

### Limpeza de Rastros
- O sistema de bypass é **irreversível**
- **Faça backup** antes de executar operações críticas
- **Teste** em ambiente controlado primeiro

### Operações Críticas
- **Desligar/Reiniciar**: Confirmação obrigatória
- **Matar Explorer**: Pode afetar a interface
- **Desativar Segurança**: Deixa o sistema vulnerável
- **Criar Usuários**: Pode comprometer a segurança

## 🔄 Atualizações e Manutenção

### Compilação Regular
- Recompile após alterações no código
- Mantenha as dependências atualizadas
- Verifique compatibilidade com .NET 6.0+

### Logs e Monitoramento
- Monitore os logs regularmente
- Verifique conexões ativas
- Mantenha backup das configurações

## 🎯 Casos de Uso Comuns

### 🧪 **Testes de Penetração**
1. Conecte ao alvo
2. Execute bypass para limpeza
3. Teste funcionalidades de controle
4. Documente resultados

### 🔍 **Análise de Segurança**
1. Capture telas para análise
2. Monitore processos ativos
3. Teste configurações de segurança
4. Identifique vulnerabilidades

### 🎓 **Estudos**
1. Simule ataques controlados
2. Teste técnicas de evasão
3. Pratique limpeza de rastros
4. Desenvolva metodologias

---

## ⚠️ Avisos

*Este repositório ainda apresenta alguns erros e comandos que não estão funcionando corretamente, mas estou trabalhando para corrigir. Você também pode utilizá-lo como base para desenvolver o seu próprio projeto. Além disso, estou desenvolvendo um kernel paralelamente. :3*

**Software é para {ESTUDO} em segurança cibernética.**
