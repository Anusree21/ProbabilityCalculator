import React, { useState } from "react";
import {
  Box,
  Button,
  TextField,
  Select,
  MenuItem,
  Typography,
} from "@mui/material";
import axios from "axios";

const Calculator = () => {
  const [aValue, setAValue] = useState("");
  const [bValue, setBValue] = useState("");
  const [operation, setOperation] = useState(1);
  const [result, setResult] = useState(null);
  const [error, setError] = useState("");

  const handleCalculate = async () => {
    setError("");

    if (aValue === "" || bValue === "") {
      setError("Both probability values are required");
      return;
    }
    if (aValue < 0 || aValue > 1 || bValue < 0 || bValue > 1) {
      setError("Values must be between 0 and 1");
      return;
    }

    try {
      const response = await axios.post(
        "https://localhost:7165/api/v1/investment/probabilty-calculator/calculate",
        {
          ProbabilityValueA: parseFloat(aValue),
          ProbabilityValueB: parseFloat(bValue),
          OperationType: operation,
        },
      );

      setResult(response.data);
    } catch (err) {
      console.error(err);
      setError("Error calling API");
    }
  };

  return (
    <Box
      sx={{
        p: 4,
        maxWidth: 500,
        margin: "auto",
        border: "1px solid #ccc",
        borderRadius: 2,
      }}
    >
      <Typography variant="h5" sx={{ mb: 2 }}>
        Investor Probability Calculator
      </Typography>

      <TextField
        fullWidth
        type="number"
        label="Probability A"
        variant="outlined"
        value={aValue}
        onChange={(e) => setAValue(e.target.value)}
        sx={{ mb: 2 }}
      />

      <TextField
        fullWidth
        type="number"
        label="Probability B"
        variant="outlined"
        value={bValue}
        onChange={(e) => setBValue(e.target.value)}
        sx={{ mb: 2 }}
      />

      <Select
        fullWidth
        value={operation}
        onChange={(e) => setOperation(e.target.value)}
        sx={{ mb: 2 }}
      >
        <MenuItem value={1}>CombinedWith</MenuItem>
        <MenuItem value={2}>Either</MenuItem>
      </Select>

      <Button fullWidth variant="contained" onClick={handleCalculate}>
        Calculate
      </Button>

      {error && (
        <Typography color="error" sx={{ mt: 2 }}>
          {error}
        </Typography>
      )}
      {result !== null && (
        <Typography sx={{ mt: 2 }}>Result: {result}</Typography>
      )}
    </Box>
  );
};

export default Calculator;
