<script setup lang="ts">
defineProps<{
  isConnected: boolean
  gamePhase: string
}>()

defineEmits(['connect', 'refresh', 'mock'])
</script>

<template>
  <header class="header">
    <div class="header-left">
      <h1 class="title">
        <span class="title-icon">⚔️</span>
        Game Info
      </h1>
      <span class="phase-badge" :class="gamePhase.toLowerCase()">
        {{ gamePhase }}
      </span>
    </div>
    <div class="header-right">
      <span class="status" :class="{ connected: isConnected }">
        {{ isConnected ? '● Connected' : '○ Disconnected' }}
      </span>
      <button class="btn secondary" @click="$emit('connect')">
        {{ isConnected ? 'Reconnect' : 'Connect' }}
      </button>
      <button class="btn primary" @click="$emit('refresh')" :disabled="!isConnected">
        Refresh
      </button>
      <button class="btn ghost" @click="$emit('mock')">
        Mock
      </button>
    </div>
  </header>
</template>

<style scoped>
.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 16px 24px;
  background: var(--bg-secondary);
  border-radius: 12px;
  border: 1px solid var(--border-color);
}

.header-left {
  display: flex;
  align-items: center;
  gap: 16px;
}

.title {
  font-size: 1.4rem;
  font-weight: 700;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
  display: flex;
  align-items: center;
  gap: 10px;
}

.title-icon {
  font-size: 1.2rem;
}

.phase-badge {
  padding: 5px 12px;
  border-radius: 16px;
  font-size: 0.8rem;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  background: var(--border-color);
  color: var(--text-secondary);
}

.phase-badge.inprogress {
  background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%);
  color: #fff;
}

.phase-badge.champselect {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: #fff;
}

.header-right {
  display: flex;
  align-items: center;
  gap: 10px;
}

.status {
  font-size: 0.85rem;
  color: var(--accent-red);
  font-weight: 500;
  margin-right: 8px;
}

.status.connected {
  color: var(--accent-green);
}
</style>
