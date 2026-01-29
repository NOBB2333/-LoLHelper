<script setup lang="ts">
</script>

<template>
  <div class="settings-page">
    <div class="page-header">
      <h1>⚙️ 设置</h1>
      <p class="subtitle">自定义您的应用偏好</p>
    </div>
    
    <div class="placeholder">
      <div class="placeholder-icon">🔧</div>
      <h2>功能开发中</h2>
      <p>此功能正在开发中，敬请期待...</p>
    </div>
  </div>
</template>

<style scoped>
.settings-page {
  height: 100%;
  padding: 20px;
  display: flex;
  flex-direction: column;
}

.page-header {
  margin-bottom: 24px;
}

.page-header h1 {
  font-size: 1.5rem;
  margin-bottom: 4px;
}

.subtitle {
  color: var(--text-muted);
  font-size: 0.9rem;
}

.placeholder {
  flex: 1;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  color: var(--text-secondary);
}

.placeholder-icon {
  font-size: 4rem;
  margin-bottom: 16px;
  opacity: 0.5;
}

.placeholder h2 {
  font-size: 1.2rem;
  margin-bottom: 8px;
}

.placeholder p {
  color: var(--text-muted);
}
</style>
