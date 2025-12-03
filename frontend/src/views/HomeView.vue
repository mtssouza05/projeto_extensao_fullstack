<template>
  <v-container class="home-container">
    <v-row justify="center" align="center" class="fill-height">
      <v-col cols="12" md="10" lg="8">
        <!-- Hero Section -->
        <div class="text-center mb-12">
          <h1 class="text-h2 font-weight-bold mb-4 hero-title">
            ☀️ Sistema de Previsão do Tempo
          </h1>
          <p class="text-h6 text-grey-darken-1 mb-8">
            Acompanhe a previsão do tempo em tempo real, compare cidades e visualize dados climáticos
          </p>
        </div>

        <!-- Cards de Navegação -->
        <v-row>
          <v-col cols="12" md="4">
            <v-card 
              class="feature-card pa-6" 
              elevation="4" 
              rounded="xl"
              @click="$router.push('/dashboard')"
            >
              <div class="feature-icon mb-4">📚</div>
              <v-card-title class="text-h5 mb-2">Informações gerais</v-card-title>
              <v-card-text>
                Visualize climas e dados gerais das cidades brasileiras em um único painel
              </v-card-text>
              <v-btn color="primary" variant="text" class="mt-2">
                Acessar Dashboard →
              </v-btn>
            </v-card>
          </v-col>

          <v-col cols="12" md="4">
            <v-card 
              class="feature-card pa-6" 
              elevation="4" 
              rounded="xl"
              @click="$router.push('/forecast')"
            >
              <div class="feature-icon mb-4">🌡️</div>
              <v-card-title class="text-h5 mb-2">Previsão</v-card-title>
              <v-card-text>
                Confira a previsão horária detalhada com gráficos de temperatura
              </v-card-text>
              <v-btn color="primary" variant="text" class="mt-2">
                Ver Previsão →
              </v-btn>
            </v-card>
          </v-col>

          <v-col cols="12" md="4">
            <v-card 
              class="feature-card pa-6" 
              elevation="4" 
              rounded="xl"
              @click="$router.push('/compare')"
            >
              <div class="feature-icon mb-4">🔄</div>
              <v-card-title class="text-h5 mb-2">Comparar</v-card-title>
              <v-card-text>
                Compare o clima entre diferentes cidades lado a lado
              </v-card-text>
              <v-btn color="primary" variant="text" class="mt-2">
                Comparar Cidades →
              </v-btn>
            </v-card>
          </v-col>
        </v-row>

        
       
      </v-col>
    </v-row>
  </v-container>
</template>

<script setup lang="ts">
</script>

<style scoped>
.home-container {
  min-height: 80vh;
  padding-top: 4rem;
}

.hero-title {
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  -webkit-background-clip: text;
  background-clip: text;
}

.feature-card {
  cursor: pointer;
  transition: all 0.3s ease;
  height: 100%;
}

.feature-card:hover {
  transform: translateY(-8px);
  box-shadow: 0 12px 24px rgba(0, 0, 0, 0.15) !important;
}

.feature-icon {
  font-size: 4rem;
  text-align: center;
}
</style>