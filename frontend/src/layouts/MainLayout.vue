<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'

const router = useRouter()
const route = useRoute()

// 侧边栏折叠状态（从 localStorage 读取）
const collapsed = ref(false)

onMounted(() => {
  const saved = localStorage.getItem('sidebar-collapsed')
  if (saved !== null) {
    collapsed.value = saved === 'true'
  }
})

// 保存折叠状态到 localStorage
watch(collapsed, (value) => {
  localStorage.setItem('sidebar-collapsed', String(value))
})

const toggleSidebar = () => {
  collapsed.value = !collapsed.value
}

const navItems = computed(() => 
  router.getRoutes()
    .filter(r => r.meta?.title)
    .map(r => ({
      path: r.path,
      title: r.meta.title as string,
      icon: r.meta.icon as string,
      active: route.path === r.path
    }))
)

const navigateTo = (path: string) => {
  router.push(path)
}
</script>

<template>
  <div class="layout">
    <!-- 侧边栏 -->
    <aside class="sidebar" :class="{ collapsed }">
      <div class="sidebar-header">
        <span class="logo">⚔️</span>
        <span class="app-name" v-show="!collapsed">LoL Helper</span>
      </div>
      
      <nav class="nav-menu">
        <button
          v-for="item in navItems"
          :key="item.path"
          class="nav-item"
          :class="{ active: item.active }"
          :title="collapsed ? item.title : ''"
          @click="navigateTo(item.path)"
        >
          <span class="nav-icon">{{ item.icon }}</span>
          <span class="nav-text" v-show="!collapsed">{{ item.title }}</span>
        </button>
      </nav>
      
      <!-- 折叠按钮 -->
      <div class="sidebar-footer">
        <button class="toggle-btn" @click="toggleSidebar" :title="collapsed ? '展开' : '收起'">
          {{ collapsed ? '»' : '«' }}
        </button>
        <span class="version" v-show="!collapsed">v1.0.0</span>
      </div>
    </aside>
    
    <!-- 主内容区 -->
    <main class="main-content">
      <router-view />
    </main>
  </div>
</template>

<style scoped>
.layout {
  display: flex;
  height: 100vh;
  overflow: hidden;
}

/* 侧边栏 */
.sidebar {
  width: 160px;
  background: var(--bg-secondary);
  border-right: 1px solid var(--border-color);
  display: flex;
  flex-direction: column;
  flex-shrink: 0;
  transition: width 0.2s ease;
}

.sidebar.collapsed {
  width: 52px;
}

.sidebar-header {
  padding: 12px;
  display: flex;
  align-items: center;
  gap: 8px;
  border-bottom: 1px solid var(--border-color);
  min-height: 48px;
}

.logo {
  font-size: 1.3rem;
  flex-shrink: 0;
}

.app-name {
  font-weight: 600;
  font-size: 0.9rem;
  color: var(--text-primary);
  white-space: nowrap;
  overflow: hidden;
}

/* 导航菜单 */
.nav-menu {
  flex: 1;
  padding: 8px 6px;
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.nav-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 10px;
  border: none;
  background: transparent;
  border-radius: 8px;
  cursor: pointer;
  transition: all 0.2s;
  color: var(--text-secondary);
  font-size: 0.85rem;
  text-align: left;
  width: 100%;
}

.sidebar.collapsed .nav-item {
  justify-content: center;
  padding: 10px 8px;
}

.nav-item:hover {
  background: var(--bg-card);
  color: var(--text-primary);
}

.nav-item.active {
  background: var(--accent-blue);
  color: white;
}

.nav-icon {
  font-size: 1.1rem;
  flex-shrink: 0;
  width: 20px;
  text-align: center;
}

.nav-text {
  font-weight: 500;
  white-space: nowrap;
  overflow: hidden;
}

/* 底部 */
.sidebar-footer {
  padding: 8px;
  border-top: 1px solid var(--border-color);
  display: flex;
  align-items: center;
  gap: 8px;
}

.toggle-btn {
  width: 32px;
  height: 32px;
  border: 1px solid var(--border-color);
  background: var(--bg-card);
  border-radius: 6px;
  cursor: pointer;
  font-size: 1rem;
  color: var(--text-muted);
  transition: all 0.2s;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.toggle-btn:hover {
  background: var(--bg-secondary);
  color: var(--text-primary);
  border-color: var(--accent-blue);
}

.version {
  font-size: 0.7rem;
  color: var(--text-muted);
  white-space: nowrap;
}

/* 主内容区 */
.main-content {
  flex: 1;
  overflow: hidden;
  display: flex;
  flex-direction: column;
}
</style>
