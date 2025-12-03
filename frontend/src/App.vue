<template>
  <v-app>
    <!-- App Bar (Barra de Navegação) -->
    <v-app-bar color="primary" elevation="2" app>
      <v-app-bar-nav-icon @click="drawer = !drawer" class="d-md-none"></v-app-bar-nav-icon>

      <v-toolbar-title class="text-h6 font-weight-bold">
        <div style="display: flex; gap: 5px;">
          <v-img src="/tempo_certo_icon.png" alt="Tempo Certo" contain max-width="32" max-height="32"
            class="mr-2"></v-img>
          <span>Tempo Certo Climatologia</span>
          
        </div>

      </v-toolbar-title>



      <v-spacer></v-spacer>

      <!-- Menu Desktop -->
      <div class="d-none d-md-flex">
        <v-btn v-for="item in menuItems" :key="item.path" :to="item.path" variant="text"
          :active="$route.path === item.path">
          {{ item.icon }} {{ item.title }}
        </v-btn>
      </div>
    </v-app-bar>

    <!-- Navigation Drawer (Mobile) -->
    <v-navigation-drawer v-model="drawer" temporary app>
      <v-list>
        <v-list-item prepend-icon="mdi-weather-partly-cloudy" title="Weather App"
          subtitle="Sistema de Previsão"></v-list-item>
      </v-list>

      <v-divider></v-divider>

      <v-list density="compact" nav>
        <v-list-item v-for="item in menuItems" :key="item.path" :to="item.path" :title="item.title"
          :prepend-icon="item.icon" :active="$route.path === item.path"></v-list-item>
      </v-list>
    </v-navigation-drawer>

    <!-- Main Content -->
    <v-main>
      <router-view />
    </v-main>
  </v-app>
</template>

<script setup lang="ts">
import { ref } from 'vue'

const drawer = ref(false)

const menuItems = [
  { title: 'Home', path: '/', icon: '🏠' },
  { title: 'Informações Gerais', path: '/dashboard', icon: '📚' },
  { title: 'Previsão', path: '/forecast', icon: '🌡️' },
  { title: 'Comparar', path: '/compare', icon: '🔄' },
]
</script>

<style>
html,
body,
#app {
  height: 100%;
  margin: 0;
  font-family: 'Inter', 'Roboto', sans-serif;
  background: linear-gradient(135deg, #f8fafc 0%, #e2e8f0 100%);
}

.v-application {
  background: transparent !important;
}

.v-card {
  background-color: #ffffff !important;
  border-radius: 12px;
  border: 1px solid #e5e7eb;
  box-shadow: 0 6px 12px rgba(0, 0, 0, 0.05);
}

.v-card-title {
  color: #1e293b !important;
  font-weight: 600;
}

.v-card-text {
  color: #475569 !important;
}

.v-btn {
  text-transform: none;
  border-radius: 8px;
  font-weight: 500;
}

.v-field {
  border-radius: 8px !important;
}

/* App Bar personalizada */
.v-toolbar-title {
  color: white !important;
}

.v-btn--active {
  background-color: rgba(255, 255, 255, 0.2) !important;
}
</style>