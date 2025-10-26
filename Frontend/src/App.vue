<template>
  <div id="app">
    <header>
      <nav>
        <router-link to="/">📋 Список заявок</router-link>
        <router-link to="/create">➕ Добавить заявку</router-link>
      </nav>
    </header>

    <main>
      <router-view />
    </main>
  </div>
</template>

<script setup>
// Ничего не нужно импортировать — всё работает через <router-view />
</script>

<style scoped>
#app {
  font-family: sans-serif;
  padding: 20px;
}
nav {
  display: flex;
  gap: 20px;
  margin-bottom: 20px;
}
router-link {
  text-decoration: none;
  color: #42b983;
}
router-link:hover {
  text-decoration: underline;
}
</style>