module.exports = {
  testEnvironment: 'jsdom',
  setupFilesAfterEnv: ['<rootDir>/setupTests.js'],
  testMatch: ['<rootDir>/src/__tests__/**/*.test.{js,jsx}'],
  moduleNameMapper: { '\\.css$': '<rootDir>/src/__tests__/styleMock.js' },
  collectCoverageFrom: ['src/**/*.{js,jsx}', '!src/main.jsx', '!src/__tests__/**']
};
