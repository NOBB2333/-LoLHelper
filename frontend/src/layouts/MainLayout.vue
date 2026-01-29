<script setup lang="ts">
import { ref, computed, watch, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { Home, Gamepad2, BarChart3, Settings, Swords, ChevronLeft, ChevronRight } from 'lucide-vue-next'

const router = useRouter()
const route = useRoute()

// 图标映射
const iconComponents: Record<string, any> = {
  'Home': Home,
  'Gamepad2': Gamepad2,
  'BarChart3': BarChart3,
  'Settings': Settings,
}

// 侧边栏折叠状态
const collapsed = ref(false)

onMounted(() => {
  const saved = localStorage.getItem('sidebar-collapsed')
  if (saved !== null) {
    collapsed.value = saved === 'true'
  }
})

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
  <div class="flex h-screen bg-base-200">
    <!-- Sidebar -->
    <aside 
      class="flex flex-col bg-base-100 border-r border-base-300 transition-all duration-300 ease-in-out will-change-[width]"
      :class="collapsed ? 'w-16' : 'w-56'"
    >
      <!-- Header -->
      <div class="flex items-center gap-3 p-4 h-16 border-b border-base-300">
        <Swords class="w-6 h-6 text-primary" />
        <span 
          v-show="!collapsed" 
          class="font-bold text-base-content truncate"
        >
          LoL Helper
        </span>
      </div>
      
      <!-- Navigation -->
      <nav class="flex-1 py-3 px-3">
        <ul class="flex flex-col gap-2">
          <li v-for="item in navItems" :key="item.path">
            <a 
              @click="navigateTo(item.path)"
              class="flex items-center rounded-lg transition-all duration-300 cursor-pointer overflow-hidden whitespace-nowrap h-12"
              :class="[
                'px-3.5', /* Fixed left padding for icon stability */
                collapsed ? 'w-12 mx-auto' : 'w-full gap-3',
                item.active ? 'bg-primary text-white' : 'hover:bg-base-200 text-base-content'
              ]"
              :title="collapsed ? item.title : ''"
            >
              <component :is="iconComponents[item.icon]" class="w-5 h-5 flex-shrink-0" />
              
              <span 
                class="transition-all duration-300 ease-in-out origin-left ml-3"
                :class="collapsed ? 'w-0 opacity-0 scale-x-0' : 'w-auto opacity-100 scale-x-100'"
              >
                {{ item.title }}
              </span>
            </a>
          </li>
        </ul>
      </nav>
      
      <!-- Footer -->
      <div class="p-2 border-t border-base-300 flex items-center gap-2">
        <button 
          class="btn btn-sm btn-square btn-ghost"
          @click="toggleSidebar" 
          :title="collapsed ? '展开' : '收起'"
        >
          <ChevronRight v-if="collapsed" class="w-4 h-4" />
          <ChevronLeft v-else class="w-4 h-4" />
        </button>
        <span v-show="!collapsed" class="text-xs text-base-content/50">v1.0.0</span>
      </div>
    </aside>
    
    <!-- Main Content -->
    <main class="flex-1 overflow-hidden flex flex-col bg-base-100">
      <router-view />
    </main>
  </div>
</template>
